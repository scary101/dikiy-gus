using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModel
{
    public class AuthViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public AuthViewModel(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        public async Task<bool> RegisterUserAsync(RegisterDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> LoginUserAsync(LoginDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<string?> VerifyCodeAsync(VerifyCodeDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/verifycode", model);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
                if (!string.IsNullOrEmpty(result?.Token))
                {
                    await _authService.SetTokenAsync(result.Token);
                    return result.Token;
                }
            }
            return null;
        }

        public async Task<bool> SendResetLinkAsync(EmailDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/resetlink", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/resetpassword", model);
            return response.IsSuccessStatusCode;
        }
    }

    public class AuthResponse
    {
        public string Token { get; set; }
    }
}