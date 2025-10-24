using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs.ProductDTOs.ProductCardDTOs;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModel
{
    public class CartViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public CartViewModel(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        public async Task<bool> AddToCartAsync(int productId)
        {
            var response = await _httpClient.PostAsync($"api/cart/add/{productId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> MinusCartAsync(int productId)
        {
            var response = await _httpClient.PutAsync($"api/cart/minus/{productId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<CartCardDto>> GetCartAsync()
        {
            var response = await _httpClient.GetAsync("api/cart");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CartCardDto>>() ?? new List<CartCardDto>();
        }

        public async Task<decimal> GetCartTotalAsync()
        {
            var response = await _httpClient.GetAsync("api/cart/total");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<decimal>();
        }

        public async Task<bool> RemoveCartItemAsync(int productId)
        {
            var response = await _httpClient.DeleteAsync($"api/cart/{productId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ClearCartAsync()
        {
            var response = await _httpClient.DeleteAsync("api/cart/clear");
            return response.IsSuccessStatusCode;
        }
    }
}