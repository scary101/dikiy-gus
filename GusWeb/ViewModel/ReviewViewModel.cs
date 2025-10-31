
using GusWeb.Models.DTOs.ReviewDTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class ReviewViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public ReviewViewModel(HttpClient httpClient, IAuthService authService)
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

        public async Task<bool> CreateReviewAsync(CreateReviewDto model)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync("api/review", model);
            return response.IsSuccessStatusCode;
        }
        public async Task<bool> GetCanUserReview(int productId)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync($"api/review/check/{productId}");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<bool>();
                return result;
            }
            return false;
        }

        public async Task<List<UserReviewDto>> GetUserReviewsAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/review/my");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<UserReviewDto>>() ?? new List<UserReviewDto>();
        }

        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.DeleteAsync($"api/review/{reviewId}");
            return response.IsSuccessStatusCode;
        }
    }
}