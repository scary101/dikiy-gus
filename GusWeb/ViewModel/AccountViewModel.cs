using GusWeb.Models.DTOs.AccountDTOs;
using GusWeb.Models.DTOs.AdminDTOs;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class AccountViewModel
    {
        private readonly HttpClient _httpClient;
        

        public AccountViewModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
           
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