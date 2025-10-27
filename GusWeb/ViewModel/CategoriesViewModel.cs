
using GusWeb.Models.DTOs.CategoryDTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class CategoriesViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public CategoriesViewModel(HttpClient httpClient, IAuthService authService)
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

        public async Task<bool> AddCategoryAsync(CreateCategoryDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync("api/categories/add", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/categories/getAll");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
        }

        public async Task<List<CategoryDto>> GetParentCategoriesAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/categories/getparent");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
        }

        public async Task<List<CategoryDto>> GetSubCategoriesAsync(int id)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync($"api/categories/getsub/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
        }

        public async Task<bool> UpdateCategoryAsync(CategoryDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PutAsJsonAsync($"api/categories/update/{model.Id}", model);
            return response.IsSuccessStatusCode;
        }
    }
}