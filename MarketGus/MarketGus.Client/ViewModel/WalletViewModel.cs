using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs.WalletDTOs;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModels
{
    public class WalletViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public WalletViewModel(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        public async Task<WalletDto?> GetBalanceAsync()
        {
            var response = await _httpClient.GetAsync("api/wallet/balance");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<WalletDto>();
        }

        public async Task<List<AccrualDto>> GetTransactionsAsync()
        {
            var response = await _httpClient.GetAsync("api/wallet/transactions");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<AccrualDto>>() ?? new List<AccrualDto>();
        }
    }
}