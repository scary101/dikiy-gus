
using GusWeb.Models.DTOs.ProductDTOs.ProductCardDTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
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

        private async Task AddAuthHeaderAsync()
        {
            var token = await _authService.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<bool> ToggleFavoriteAsync(int productId)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsync($"api/favorites/toggle/{productId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ProductCardDto>> GetFavoritesAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/favorites");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<ProductCardDto>>() ?? new List<ProductCardDto>();
        }

        public async Task<bool> ClearFavoritesAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.DeleteAsync("api/favorites/clear");
            return response.IsSuccessStatusCode;
        }
    }
}