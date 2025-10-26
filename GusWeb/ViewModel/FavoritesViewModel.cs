
using GusWeb.Models.DTOs.ProductDTOs.ProductCardDTOs;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class FavoritesViewModel
    {
        private readonly HttpClient _httpClient;
        

        public FavoritesViewModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
           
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