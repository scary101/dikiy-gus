using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs.ProductDTOs;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModels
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

        public async Task<bool> AddCharacteristicAsync(CharacteristicDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/characteristic/add", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AddDependAsync(DependCharacterCategoryDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/characteristic/add-depend", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<CharacteristicDto>> GetAllCharacteristicsAsync()
        {
            var response = await _httpClient.GetAsync("api/characteristic/all");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CharacteristicDto>>() ?? new List<CharacteristicDto>();
        }

        public async Task<List<CharacteristicDto>> GetCharacteristicsByCategoryAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/characteristic/by-category/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CharacteristicDto>>() ?? new List<CharacteristicDto>();
        }
    }
}