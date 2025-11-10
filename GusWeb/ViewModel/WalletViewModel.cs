
using GusWeb.Models.DTOs.WalletDTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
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

        private async Task AddAuthHeaderAsync()
        {
            var token = await _authService.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<WalletDto?> GetBalanceAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/wallet/balance");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<WalletDto>();
        }

        public async Task<List<AccrualDto>> GetTransactionsAsync(DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            await AddAuthHeaderAsync();

            var query = new List<string>();
            if (dateFrom.HasValue)
                query.Add($"dateFrom={dateFrom.Value:yyyy-MM-dd}");
            if (dateTo.HasValue)
                query.Add($"dateTo={dateTo.Value:yyyy-MM-dd}");

            var queryString = query.Count > 0 ? "?" + string.Join("&", query) : string.Empty;

            var response = await _httpClient.GetAsync($"api/wallet/transactions{queryString}");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<AccrualDto>>() ?? new List<AccrualDto>();
        }

    }
}