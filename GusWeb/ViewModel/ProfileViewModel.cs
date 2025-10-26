using GusWeb.Models.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class ProfileViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public bool LastResponseSuccess { get; private set; } = false;

        public ProfileViewModel(HttpClient httpClient, IAuthService authService)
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

        public async Task<UserDetailsDto?> GetProfileAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/Profile");
            LastResponseSuccess = response.IsSuccessStatusCode;

            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<UserDetailsDto>();
        }

        public async Task<bool> UpdateUserDetailsAsync(UserDetailsDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PutAsJsonAsync("api/profile/upsertDetails", model);
            LastResponseSuccess = response.IsSuccessStatusCode;
            return response.IsSuccessStatusCode;
        }

        public async Task<AdressResponseDto?> AddAddressAsync(AdressCreateDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync("api/profile/addAdress", model);
            LastResponseSuccess = response.IsSuccessStatusCode;

            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<AdressResponseDto>();
        }

        public async Task<AdressResponseDto?> UpdateAddressAsync(int addressId, AdressUpdateDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PutAsJsonAsync($"api/profile/changeAdress/{addressId}", model);
            LastResponseSuccess = response.IsSuccessStatusCode;

            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<AdressResponseDto>();
        }

        public async Task<AdressResponseDto?> GetAddressAsync(int addressId)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync($"api/profile/getAdress/{addressId}");
            LastResponseSuccess = response.IsSuccessStatusCode;

            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<AdressResponseDto>();
        }
        public async Task<bool> DeleteAdress(int addressId)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PutAsync($"api/profile/delete/{addressId}", content: null);
            LastResponseSuccess = response.IsSuccessStatusCode;
            return response.IsSuccessStatusCode;
        }
        public async Task LogoutAsync()
        {
            await _authService.RemoveTokenAsync();
        }
        public async Task<string?> GetRole()
        {
            await AddAuthHeaderAsync();

            var response = await _httpClient.GetAsync("api/profile/getrole");
            LastResponseSuccess = response.IsSuccessStatusCode;

            if (!response.IsSuccessStatusCode)
                return null;

            var role = await response.Content.ReadAsStringAsync();
            return role;
        }


    }
}
