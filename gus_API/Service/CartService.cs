using gus_API.Models;
using gus_API.Models.DTOs.ProductDTOs.ProductCardDTOs;
using Microsoft.EntityFrameworkCore;

namespace gus_API.Service
{
    public class CartService
    {
        private readonly AppDbContext _context;
        private readonly UserService _userService;

        public CartService(AppDbContext context, UserService userService)
        {
            _context = context;
            _userService = userService;
        }

        public async Task AddCart(int productId)
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
                throw new InvalidOperationException("Пользователь не найден или не авторизован");

            var product = await _context.Products.FindAsync(productId);
            if (product == null || product.Stock <= 0 || product.IsActive == false)
                throw new InvalidOperationException("Товар не найден или закончился");

            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == user.Id);

            if (cartItem != null)
            {
                if (cartItem.Quantity >= product.Stock)
                {
                    return;
                }
                
                cartItem.Quantity++;
            }
            else
            {
                var newCart = new Cart
                {
                    UserId = user.Id,
                    ProductId = product.Id,
                    Quantity = 1
                };
                _context.Carts.Add(newCart);
            }

            await _context.SaveChangesAsync();
        }


        public async Task MinusCart(int productId)
        {
            var user = await _userService.GetCurrentUserAsync();

            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == user.Id);

            if (cartItem == null)
                throw new InvalidOperationException("Товар не найден в корзине");

            if (cartItem.Quantity > 1)
            {
                cartItem.Quantity--;
            }
            else
            {
                _context.Carts.Remove(cartItem);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<CartCardDto>> GetCart()
        {
            var user = await _userService.GetCurrentUserAsync();

            var cartItems = await _context.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == user.Id)
                .ToListAsync();

            var cartList = cartItems.Select(c => new CartCardDto
            {
                Id = c.Product.Id,
                Name = c.Product.Name,
                Price = c.Product.Price,
                PhotoPath = c.Product.PhotoPath,
                Quantity = c.Quantity,
                FinalyPrice = c.Product.Price * c.Quantity
            }).ToList();

            return cartList;
        }
        public async Task<decimal> GetCartTotal()
        {
            var user = await _userService.GetCurrentUserAsync();

            var total = await _context.Carts
                .Where(c => c.UserId == user.Id)
                .SumAsync(c => c.Product.Price * c.Quantity);

            return total;
        }
        public async Task RemoveCartItem(int productId)
        {
            var user = await _userService.GetCurrentUserAsync();

            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == user.Id);

            if (cartItem == null)
                throw new InvalidOperationException("Товар не найден в корзине");

            _context.Carts.Remove(cartItem);
            await _context.SaveChangesAsync();
        }
        public async Task ClearCart()
        {
            var user = await _userService.GetCurrentUserAsync();

            var cartItems = await _context.Carts
                .Where(c => c.UserId == user.Id)
                .ToListAsync();

            if (cartItems.Any())
            {
                _context.Carts.RemoveRange(cartItems);
                await _context.SaveChangesAsync();
            }
        }

    }
}
