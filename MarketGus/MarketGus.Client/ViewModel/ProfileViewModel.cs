using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModels
{
    public class ProfileViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public ProfileViewModel(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        public async Task<UserDetailsDto?> GetProfileAsync()
        {
            var response = await _httpClient.GetAsync("api/profile");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<UserDetailsDto>();
        }

        public async Task<bool> UpdateUserDetailsAsync(UserDetailsDto model)
        {
            var response = await _httpClient.PutAsJsonAsync("api/profile/upsertDetails", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<AdressResponseDto?> AddAddressAsync(AdressCreateDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/profile/addAdress", model);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<AdressResponseDto>();
            }
            return null;
        }

        public async Task<AdressResponseDto?> UpdateAddressAsync(int addressId, AdressUpdateDto model)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/profile/changeAdress/{addressId}", model);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<AdressResponseDto>();
            }
            return null;
        }

        public async Task<AdressResponseDto?> GetAddressAsync(int addressId)
        {
            var response = await _httpClient.GetAsync($"api/profile/getAdress/{addressId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<AdressResponseDto>();
            }
            return null;
        }
    }
}