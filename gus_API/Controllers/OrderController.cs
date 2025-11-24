using gus_API.Models.DTOs.OrderDTOs;
using gus_API.Models.Enums;
using gus_API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gus_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrderController(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto model)
        {
            var order = await _orderService.CreateOrderFromCart(model.AddressId);
            return Ok(new { message = "Заказ успешно создан", orderId = order.Id });
        }

        [HttpGet("my")]
        public async Task<ActionResult<List<OrderDto>>> GetClientOrders()
        {
            var orders = await _orderService.GetAllOrdersCliient();
            return Ok(orders);
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<List<OrderDto>>> GetOrdersByStatus(OrderStatusEnum status)
        {
            var orders = await _orderService.GetAllOrdersByStatus(status);
            return Ok(orders);
        }
        [Authorize]
        [HttpPut("{orderId}/status/{newStatus}")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, OrderStatusEnum newStatus)
        {
            await _orderService.UpdateOrderStatus(orderId, newStatus);
            return Ok(new { message = $"Статус заказа #{orderId} изменён на {newStatus}" });
        }
    }
}
