using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs.ProductDTOs.ProductCardDTOs;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModels
{
    public class FavoritesViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public FavoritesViewModel(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        public async Task<bool> ToggleFavoriteAsync(int productId)
        {
            var response = await _httpClient.PostAsync($"api/favorites/toggle/{productId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ProductCardDto>> GetFavoritesAsync()
        {
            var response = await _httpClient.GetAsync("api/favorites");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<ProductCardDto>>() ?? new List<ProductCardDto>();
        }

        public async Task<bool> ClearFavoritesAsync()
        {
            var response = await _httpClient.DeleteAsync("api/favorites/clear");
            return response.IsSuccessStatusCode;
        }
    }
}