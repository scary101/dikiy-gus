using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs;
using MarketGus.Models.DTOs.AccountDTOs;
using MarketGus.Models.DTOs.AdminDTOs;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModels
{
    public class SellerViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public SellerViewModel(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        public async Task<bool> RegisterEntrepreneurAsync(EntrepreneurDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/seller/register", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ToggleEntrepreneurAsync(int id)
        {
            var response = await _httpClient.PostAsync($"api/seller/toggle/{id}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<EntrepreneurDto?> GetMyEntrepreneurAsync()
        {
            var response = await _httpClient.GetAsync("api/seller/me");
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return null;
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<EntrepreneurDto>();
        }

        public async Task<List<AdminEpDto>> GetAllEntrepreneursAsync()
        {
            var response = await _httpClient.GetAsync("api/seller/getall");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<AdminEpDto>>() ?? new List<AdminEpDto>();
        }

        public async Task<EpDetailDto?> GetEntrepreneurByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/seller/getById/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<EpDetailDto>();
        }
    }
}