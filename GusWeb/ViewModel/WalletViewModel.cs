
using GusWeb.Models.DTOs.WalletDTOs;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class WalletViewModel
    {
        private readonly HttpClient _httpClient;
        

        public WalletViewModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
           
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