using GusWeb.Models.DTOs;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModel
{
    public class AuthViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public bool LastResponseSuccess { get; private set; } = false;

        public AuthViewModel(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        /// <summary>Регистрирует нового пользователя</summary>
        public async Task<string> RegisterUserAsync(RegisterDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", model);
            LastResponseSuccess = response.IsSuccessStatusCode;
            return await response.Content.ReadAsStringAsync();
        }

        /// <summary>Выполняет вход пользователя</summary>
        public async Task<string?> LoginUserAsync(LoginDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", model);
            LastResponseSuccess = response.IsSuccessStatusCode;
            return await response.Content.ReadAsStringAsync();
        }

        /// <summary>Проверяет код верификации и сохраняет токен</summary>
        public async Task<string?> VerifyCodeAsync(VerifyCodeDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/verifycode", model);
            LastResponseSuccess = response.IsSuccessStatusCode;

            var message = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
                if (!string.IsNullOrEmpty(result?.Token))
                {
                    await _authService.SetTokenAsync(result.Token);
                    LastResponseSuccess = true;
                }
                else
                {
                    LastResponseSuccess = false;
                }
            }
            return message;
        }

        /// <summary>Отправляет ссылку для сброса пароля на email</summary>
        public async Task<bool> SendResetLinkAsync(EmailDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/resetlink", model);
            LastResponseSuccess = response.IsSuccessStatusCode;
            return response.IsSuccessStatusCode;
        }

        /// <summary>Сбрасывает пароль пользователя</summary>
        public async Task<bool> ResetPasswordAsync(ResetPasswordDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/resetpassword", model);
            LastResponseSuccess = response.IsSuccessStatusCode;
            return response.IsSuccessStatusCode;
        }

        /// <summary>Проверяет валидность токена для сброса пароля</summary>
        public async Task<bool> CheckToken(string token)
        {
            var response = await _httpClient.GetAsync($"api/auth/check-reset-token?token={token}");
            LastResponseSuccess = response.IsSuccessStatusCode;
            return response.IsSuccessStatusCode;
        }

    }

    public class AuthResponse
    {
        public string Token { get; set; }
    }
}
