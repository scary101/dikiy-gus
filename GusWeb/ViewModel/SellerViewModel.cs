
using GusWeb.Models;
using GusWeb.Models.DTOs;
using GusWeb.Models.DTOs.AccountDTOs;
using GusWeb.Models.DTOs.AdminDTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace GusWeb.Client.ViewModels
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
        private async Task AddAuthHeaderAsync()
        {
            var token = await _authService.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<StatusMessage> RegisterEntrepreneurAsync(EntrepreneurDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync("api/seller/register", model);

            if (response.IsSuccessStatusCode)
                return new StatusMessage { IsSuccess = true };
            var jsonText = await response.Content.ReadAsStringAsync();
            string errorMessage;
            using var doc = JsonDocument.Parse(jsonText);
            if (doc.RootElement.TryGetProperty("error", out var errorProp))
                errorMessage = errorProp.GetString() ?? "Произошла ошибка при регистрации.";
            else
                errorMessage = jsonText; 
            return new StatusMessage { IsSuccess = false, ErrorMessage = errorMessage };
        }

        public async Task<bool> ToggleEntrepreneurAsync(int id)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsync($"api/seller/toggle/{id}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<InfoEntrepreneurDto?> GetMyEntrepreneurAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/seller/me");
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return null;
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<InfoEntrepreneurDto>();
        }

        public async Task<List<AdminEpDto>> GetAllEntrepreneursAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/seller/getall");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<AdminEpDto>>() ?? new List<AdminEpDto>();
        }

        public async Task<EpDetailDto?> GetEntrepreneurByIdAsync(int id)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync($"api/seller/getById/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<EpDetailDto>();
        }
    }
}