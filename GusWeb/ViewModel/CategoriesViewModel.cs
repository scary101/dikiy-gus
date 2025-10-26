
using GusWeb.Models.DTOs.CategoryDTOs;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class CategoriesViewModel
    {
        private readonly HttpClient _httpClient;
        

        public CategoriesViewModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
           
        }

        public async Task<bool> AddCategoryAsync(CreateCategoryDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/categories/add", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync()
        {
            var response = await _httpClient.GetAsync("api/categories/getAll");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
        }

        public async Task<List<CategoryDto>> GetParentCategoriesAsync()
        {
            var response = await _httpClient.GetAsync("api/categories/getparent");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
        }

        public async Task<List<CategoryDto>> GetSubCategoriesAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/categories/getsub/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
        }

        public async Task<bool> UpdateCategoryAsync(CategoryDto model)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/categories/update/{model.Id}", model);
            return response.IsSuccessStatusCode;
        }
    }
}