
using GusWeb.Models.DTOs.SupllyDTOs;
using GusWeb.Models.DTOs.SupplyDTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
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

        private async Task AddAuthHeaderAsync()
        {
            var token = await _authService.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<bool> CreateSupplyAsync(SupplyCreateDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync("api/supply/create", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateSupplyStatusAsync(SupplyStatusDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PutAsJsonAsync("api/supply/status", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<SupplyListDto>> GetAllSuppliesAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/supply/all");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<SupplyListDto>>() ?? new List<SupplyListDto>();
        }

        public async Task<List<SupplyListDto>> GetMySuppliesAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/supply/my-supplies");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<SupplyListDto>>() ?? new List<SupplyListDto>();
        }

        public async Task<byte[]?> GetSupplyPdfAsync(int id)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync($"api/supply/{id}/document/pdf");
			if (response.StatusCode == System.Net.HttpStatusCode.NotFound ||
				response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return null;
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }
    }
}