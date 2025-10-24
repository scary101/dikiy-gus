using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs.OrderDTOs;
using MarketGus.Models.Enums;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModels
{
    public class OrderViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public OrderViewModel(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        public async Task<int?> CreateOrderAsync(CreateOrderDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/order", model);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<CreateOrderResponse>();
                return result?.OrderId;
            }
            return null;
        }

        public async Task<List<OrderDto>> GetClientOrdersAsync()
        {
            var response = await _httpClient.GetAsync("api/order/my");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<OrderDto>>() ?? new List<OrderDto>();
        }

        public async Task<List<OrderDto>> GetOrdersByStatusAsync(OrderStatusEnum status)
        {
            var response = await _httpClient.GetAsync($"api/order/status/{status}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<OrderDto>>() ?? new List<OrderDto>();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatusEnum newStatus)
        {
            var response = await _httpClient.PutAsync($"api/order/{orderId}/status/{newStatus}", null);
            return response.IsSuccessStatusCode;
        }
    }

    public class CreateOrderResponse
    {
        public string Message { get; set; }
        public int OrderId { get; set; }
    }
}