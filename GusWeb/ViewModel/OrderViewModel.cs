
using GusWeb.Models.DTOs.OrderDTOs;
using GusWeb.Models.Enums;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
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

        private async Task AddAuthHeaderAsync()
        {
            var token = await _authService.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<int?> CreateOrderAsync(CreateOrderDto model)
        {
            await AddAuthHeaderAsync();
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
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/order/my");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<OrderDto>>() ?? new List<OrderDto>();
        }

        public async Task<List<OrderDto>> GetOrdersByStatusAsync(OrderStatusEnum status)
        {
            await AddAuthHeaderAsync();
            var statusId = (int)status;
            var response = await _httpClient.GetAsync($"api/order/status/{statusId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<OrderDto>>() ?? new List<OrderDto>();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatusEnum newStatus)
        {
            await AddAuthHeaderAsync();
            var statusId = (int)newStatus;
            var response = await _httpClient.PutAsync($"api/order/{orderId}/status/{statusId}", null);
            return response.IsSuccessStatusCode;
        }
    }

    public class CreateOrderResponse
    {
        public string Message { get; set; }
        public int OrderId { get; set; }
    }
}