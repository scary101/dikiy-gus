
using GusWeb.Models.DTOs.ProductDTOs.ProductCardDTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModel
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

        private async Task AddAuthHeaderAsync()
        {
            var token = await _authService.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<bool> AddToCartAsync(int productId)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsync($"api/cart/add/{productId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> MinusCartAsync(int productId)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PutAsync($"api/cart/minus/{productId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<CartCardDto>> GetCartAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/cart");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CartCardDto>>() ?? new List<CartCardDto>();
        }

        public async Task<decimal> GetCartTotalAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/cart/total");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<decimal>();
        }

        public async Task<bool> RemoveCartItemAsync(int productId)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.DeleteAsync($"api/cart/{productId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ClearCartAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.DeleteAsync("api/cart/clear");
            return response.IsSuccessStatusCode;
        }
    }
}