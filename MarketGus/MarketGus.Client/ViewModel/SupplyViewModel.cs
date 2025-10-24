using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs.SupllyDTOs;
using MarketGus.Models.DTOs.SupplyDTOs;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModels
{
    public class SupplyViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public SupplyViewModel(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        public async Task<bool> CreateSupplyAsync(SupplyCreateDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/supply/create", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateSupplyStatusAsync(SupplyStatusDto model)
        {
            var response = await _httpClient.PutAsJsonAsync("api/supply/status", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<SupplyListDto>> GetAllSuppliesAsync()
        {
            var response = await _httpClient.GetAsync("api/supply/all");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<SupplyListDto>>() ?? new List<SupplyListDto>();
        }

        public async Task<List<SupplyListDto>> GetMySuppliesAsync()
        {
            var response = await _httpClient.GetAsync("api/supply/my-supplies");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<SupplyListDto>>() ?? new List<SupplyListDto>();
        }

        public async Task<byte[]?> GetSupplyPdfAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/supply/{id}/document/pdf");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }
    }
}