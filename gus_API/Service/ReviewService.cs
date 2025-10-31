using gus_API.Models;
using gus_API.Models.DTOs.ReviewDTOs;
using gus_API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace gus_API.Service
{
    public class ReviewService
    {
        private readonly AppDbContext _context;
        private readonly UserService _userService;

        public ReviewService(AppDbContext context, UserService userService)
        {
            _context = context;
            _userService = userService;
        }

        public async Task CreateReview(CreateReviewDto model)
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
                throw new InvalidOperationException("Пользователь не авторизован");
            var isReview = _context.Reviews.FirstOrDefault(i => i.UserId == user.Id && i.ProductId == model.productId);
            var product = await _context.Products.FirstOrDefaultAsync(i => i.Id == model.productId);
            if (product == null || product.IsActive == false || product.Stock <= 0 || product.Stock == null)
                throw new InvalidOperationException("Товар не найден");

            if (isReview != null)
            {
                throw new InvalidOperationException("Вы уже оставили отзыв на этот товар");
            }

            var review = new Review
            {
                ProductId= model.productId,
                UserId= user.Id,
                Rating = model.Rating,
                Text= model.Text,
                CreatedAt= DateTime.Now
            };
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
        }
        public async Task<List<UserReviewDto>> GetUserReviewsAsync()
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
                throw new InvalidOperationException("Пользователь не авторизован");
            var reviews = await _context.Reviews
                .Include(r => r.Product)
                .Where(r => r.UserId == user.Id)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new UserReviewDto
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    ProductName = r.Product.Name,
                    ProductPhotoPath = r.Product.PhotoPath,
                    Rating = r.Rating,
                    Text = r.Text,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return reviews;
        }
        public async Task DeleteReviewAsync(int reviewId)
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
                throw new InvalidOperationException("Пользователь не авторизован");
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == reviewId && r.UserId == user.Id);

            if (review == null)
                throw new InvalidOperationException("Отзыв не найден или у вас нет прав на его удаление.");

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> CanUserReviewAsync(int productId)
        {
            var user = await _userService.GetCurrentUserAsync();

            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.UserId == user.Id && r.ProductId == productId);

            if (existingReview != null)
            {
                return false;
            }

            var completedOrder = await _context.Orders
                .Include(o => o.OrderItems) 
                .FirstOrDefaultAsync(o => o.UserId == user.Id
                                          && o.StatusId == (int)OrderStatusEnum.Завершен
                                          && o.OrderItems.Any(oi => oi.ProductId == productId));

            return completedOrder != null;
        }




    }
}
