using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs.ProductDTOs;
using MarketGus.Models.DTOs.ProductDTOs.ProductCardDTOs;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModels
{
    public class CatalogViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public CatalogViewModel(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        public async Task<List<ProductCardDto>> GetMainPageCardsAsync(int count = 20)
        {
            var response = await _httpClient.GetAsync($"api/catalog/main?count={count}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<ProductCardDto>>() ?? new List<ProductCardDto>();
        }

        public async Task<List<ProductCardDto>> GetByCategoryAsync(int categoryId, int page = 1, int pageSize = 20, string? filter = null, string sortBy = "id")
        {
            var query = $"api/catalog/category/{categoryId}?page={page}&pageSize={pageSize}&sortBy={Uri.EscapeDataString(sortBy)}";
            if (!string.IsNullOrEmpty(filter))
            {
                query += $"&filter={Uri.EscapeDataString(filter)}";
            }
            var response = await _httpClient.GetAsync(query);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<ProductCardDto>>() ?? new List<ProductCardDto>();
        }

        public async Task<List<ProductCardDto>> GetByQueryAsync(string query, int page = 1, int pageSize = 20, string sortBy = "id")
        {
            var response = await _httpClient.GetAsync($"api/catalog/search?query={Uri.EscapeDataString(query)}&page={page}&pageSize={pageSize}&sortBy={Uri.EscapeDataString(sortBy)}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<ProductCardDto>>() ?? new List<ProductCardDto>();
        }

        public async Task<ProductCardEpDto> GetByEntrepreneurAsync(int epId)
        {
            var response = await _httpClient.GetAsync($"api/catalog/entrepreneur/{epId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductCardEpDto>() ?? new ProductCardEpDto();
        }

        public async Task<ProductDetailDto> GetProductDetailsAsync(int productId)
        {
            var response = await _httpClient.GetAsync($"api/catalog/{productId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductDetailDto>() ?? new ProductDetailDto();
        }
    }
}