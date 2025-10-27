
using GusWeb.Models.DTOs.ProductDTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class CharacteristicViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public CharacteristicViewModel(HttpClient httpClient, IAuthService authService)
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

        public async Task<bool> AddCharacteristicAsync(CharacteristicDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync("api/characteristic/add", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AddDependAsync(DependCharacterCategoryDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync("api/characteristic/add-depend", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<CharacteristicDto>> GetAllCharacteristicsAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/characteristic/all");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CharacteristicDto>>() ?? new List<CharacteristicDto>();
        }

        public async Task<List<CharacteristicDto>> GetCharacteristicsByCategoryAsync(int id)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync($"api/characteristic/by-category/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CharacteristicDto>>() ?? new List<CharacteristicDto>();
        }
    }
}