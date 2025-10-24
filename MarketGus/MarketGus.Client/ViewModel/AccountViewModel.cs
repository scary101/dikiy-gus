using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs.AccountDTOs;
using MarketGus.Models.DTOs.AdminDTOs;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModels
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

        public async Task<List<AccountInfoDto>> GetAllAccountsAsync()
        {
            var response = await _httpClient.GetAsync("api/account/getall");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<AccountInfoDto>>() ?? new List<AccountInfoDto>();
        }

        public async Task<bool> CreateNewUserAsync(AdminRegisterDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/account/createnew", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> BanUserAsync(int id)
        {
            var response = await _httpClient.PutAsync($"api/account/ban/{id}", null);
            return response.IsSuccessStatusCode;
        }
    }
}