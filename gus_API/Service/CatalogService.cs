using gus_API.Models;
using gus_API.Models.DTOs.ProductDTOs;
using gus_API.Models.DTOs.ProductDTOs.ProductCardDTOs;
using Microsoft.EntityFrameworkCore;
using MoreLinq;

namespace gus_API.Service
{
    public class CatalogService
    {
        private readonly AppDbContext _context;
        private readonly UserService _userService;
        public CatalogService(AppDbContext context, UserService userService)
        {
            _context = context;
            _userService = userService;
        }
        private async Task<List<ProductCardDto>> GetCards(List<Product> products)
        {
            User? user = null;

            try
            {
                user = await _userService.GetCurrentUserAsync();
            }
            catch
            {
            }

            List<int> favoriteProductIds = new();

            if (user != null)
            {
                favoriteProductIds = await _context.Favorites
                    .Where(f => f.UserId == user.Id)
                    .Select(f => f.ProductId)
                    .ToListAsync();
            }

            var cards = new List<ProductCardDto>();

            foreach (var card in products)
            {
                cards.Add(new ProductCardDto
                {
                    Id = card.Id,
                    Name = card.Name,
                    Price = card.Price,
                    Stock = card.Stock,
                    Rating = card.Rating,
                    ReviewsCount = card.ReviewsCount,
                    MagazinName = card.Entrepreneur.MagazinName,
                    PhotoPath = card.PhotoPath,
                    IsFavorite = user != null && favoriteProductIds.Contains(card.Id)
                });
            }

            return cards;
        }




        private IQueryable<Product> ApplyFilterAndSort(
            IQueryable<Product> query,
            string? filter = null,
            string sortBy = "id")
        {
            if (!string.IsNullOrEmpty(filter))
                query = query.Where(p => EF.Functions.Like(p.Name, $"%{filter}%"));

            var key = (sortBy ?? "id").Trim().ToLowerInvariant();

            query = key switch
            {
                "price" or "price_asc" or "priceasc" => query.OrderBy(p => p.Price),
                "pricedesc" or "price_desc" or "price_descending" or "price-desc" => query.OrderByDescending(p => p.Price),

                "rating" or "rating_desc" or "ratingdesc" =>
                    query.OrderByDescending(p => p.Rating.HasValue) 
                         .ThenByDescending(p => p.Rating),           

                "rating_asc" or "ratingasc" =>
                    query.OrderBy(p => p.Rating.HasValue)         
                         .ThenBy(p => p.Rating),                  

                "name" or "name_asc" or "nameasc" => query.OrderBy(p => p.Name),
                "namedesc" or "name_desc" or "name_desc" => query.OrderByDescending(p => p.Name),

                _ => query.OrderBy(p => p.Id)
            };


            return query;
        }


        public async Task<List<ProductCardDto>> GetMainPageCards(int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var products = await _context.Products
                .Where(p => p.IsActive == true && p.Stock > 0 && p.Entrepreneur.IsActive == true)
                .OrderByDescending(p => p.CreatedAt) 
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Include(p => p.Entrepreneur)
                .ToListAsync();

            if (!products.Any())
                throw new InvalidOperationException("Товары не найдены");

            var cards = await GetCards(products);
            cards = cards.Shuffle().ToList();
            return cards;
        }


        public async Task<List<ProductCardDto>> GetByCategory(
            int categoryId,
            int page = 1,
            int pageSize = 20,
            string? filter = null,
            string sortBy = "id")
        {
            var categoryIds = await _context.Categories
                .Where(c => c.Id == categoryId || c.ParentId == categoryId)
                .Select(c => c.Id)
                .ToListAsync();

            var query = _context.Products
                .Where(p => p.IsActive == true && p.Stock > 0 && p.CategoryId.HasValue && categoryIds.Contains(p.CategoryId.Value));

            query = ApplyFilterAndSort(query, filter, sortBy);

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(i => i.Entrepreneur)
                .ToListAsync();

            if (!products.Any())
                throw new InvalidOperationException("Товары не найдены");

            return await GetCards(products);
        }

        public async Task<List<ProductCardDto>> GetByQuery(
            string query,
            int page = 1,
            int pageSize = 20,
            string sortBy = "id")
        {
            var q = _context.Products
                .Where(p => p.IsActive == true && p.Name.ToLower().Contains(query.ToLower()));


            q = ApplyFilterAndSort(q, null, sortBy);

            var products = await q
                .Skip((page - 1) * pageSize)
                .Include(p => p.Entrepreneur)
                .Take(pageSize)
                .ToListAsync();

            if (!products.Any())
                throw new InvalidOperationException("Ничего не найдено");

            return await GetCards(products);
        }

        public async Task<ProductCardEpDto> GetByEp(int id)
        {
            var products = await _context.Products
                .Where(p => p.IsActive == true && p.Stock > 0 && p.EntrepreneurId == id)
                .Include(p => p.Entrepreneur)
                .ToListAsync();

            var ep = await _context.Entrepreneurs.FirstOrDefaultAsync(i => i.Id == id);

            if (ep == null)
                throw new InvalidOperationException("Предприниматель не найден");

            if (products == null || !products.Any())
                throw new InvalidOperationException("Товары не найдены");

            decimal averageRating = products
                .Where(p => p.Rating.HasValue)
                .Select(p => p.Rating.Value)
                .DefaultIfEmpty(0)
                .Average();

            int totalReviews = products
                .Where(p => p.ReviewsCount.HasValue)
                .Sum(p => p.ReviewsCount.Value);

            var cards = await GetCards(products);

            return new ProductCardEpDto
            {
                Products = cards,
                MagazineName = ep.MagazinName,
                EpName = ep.ShortName,
                AverageRating = Math.Round(averageRating, 2),
                TotalReviews = totalReviews
            };
        }

        public async Task<ProductDetailDto> GetProductDetailsAsync(int productId)
        {
            bool? isCart = false;
            bool? isFavorite = false;
            int count = 0;
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Entrepreneur)
                .Include(p => p.ProductCharacteristics)
                    .ThenInclude(pc => pc.Characteristic)
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive == true);

            if (product == null)
                throw new InvalidOperationException("Товар не найден");

            try
            {
                var user = await _userService.GetCurrentUserAsync();
                var cart = await _context.Carts.FirstOrDefaultAsync(i => i.UserId == user.Id && i.ProductId == productId);
                if (cart != null)
                {
                    isCart = true;
                    count = cart.Quantity;
                }
                var fav = await _context.Favorites.FirstOrDefaultAsync(i => i.UserId == user.Id && i.ProductId == productId);
                if (fav != null)
                {
                    isFavorite = true;
                }
            }
            catch (Exception ex) { }

            return new ProductDetailDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                IsActive = product.IsActive,
                Rating = product.Rating ?? 0,
                isCart = isCart,
                isFavorite = isFavorite,
                Quantity = count,
                ReviewsCount = product.ReviewsCount ?? 0,
                PhotoPath = product.PhotoPath,
                CreatedAt = product.CreatedAt,

                Category = product.Category == null ? null : new ProductDetailCategoryDto
                {
                    Id = product.Category.Id,
                    Name = product.Category.Name,
                    ParentId = product.Category.ParentId
                },

                Entrepreneur = new ProductDetailEntrepreneurDto
                {
                    Id = product.Entrepreneur.Id,
                    MagazinName = product.Entrepreneur.MagazinName
                },

                Characteristics = product.ProductCharacteristics.Select(pc => new ProductDetailCharacteristicDto
                {
                    Id = pc.CharacteristicId,
                    Name = pc.Characteristic.Name,
                    Unit = pc.Characteristic.Unit,
                    Value = pc.Value
                }).ToList(),

                Reviews = product.Reviews.Select(r => new ProductDetailReviewDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    Rating = r.Rating,
                    Text = r.Text,
                    UserName = r.User != null ? r.User.FirstName : "Аноним",
                    CreatedAt = r.CreatedAt
                }).ToList()
            };
        }

    }
}
