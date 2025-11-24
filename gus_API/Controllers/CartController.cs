using gus_API.Models.DTOs.ProductDTOs.ProductCardDTOs;
using gus_API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gus_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost("add/{productId}")]
        public async Task<IActionResult> AddCart(int productId)
        {
            await _cartService.AddCart(productId);
            return Ok();
        }

        [HttpPut("minus/{productId}")]
        public async Task<IActionResult> MinusCart(int productId)
        {
            await _cartService.MinusCart(productId);
            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult<List<CartCardDto>>> GetCart()
        {
            var cart = await _cartService.GetCart();
            return Ok(cart);
        }


        [HttpGet("total")]
        public async Task<ActionResult<decimal>> GetCartTotal()
        {
            var total = await _cartService.GetCartTotal();
            return Ok(total);
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> RemoveCartItem(int productId)
        {
            await _cartService.RemoveCartItem(productId);
            return Ok();
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCart();
            return Ok();
        }
    }
}
