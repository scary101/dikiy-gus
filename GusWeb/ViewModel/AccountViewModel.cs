using GusWeb.Models.DTOs.AccountDTOs;
using GusWeb.Models.DTOs.AdminDTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class AccountViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public AccountViewModel(HttpClient httpClient, IAuthService authService)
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

        public async Task<List<AccountInfoDto>> GetAllAccountsAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/account/getall");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<AccountInfoDto>>() ?? new List<AccountInfoDto>();
        }

        public async Task<bool> CreateNewUserAsync(AdminRegisterDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync("api/account/createnew", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> BanUserAsync(int id)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PutAsync($"api/account/ban/{id}", null);
            return response.IsSuccessStatusCode;
        }
        public async Task<List<AccountStatDto>> GetAccountStatsAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync($"api/account/register-stat");
            return await response.Content.ReadFromJsonAsync<List<AccountStatDto>>() ?? new List<AccountStatDto>();
        }
    }
}