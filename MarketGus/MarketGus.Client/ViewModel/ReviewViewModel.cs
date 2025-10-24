using MarketGus.Client.Service.AuthService;
using MarketGus.Models.DTOs.ReviewDTOs;
using System.Net.Http.Json;

namespace MarketGus.Client.ViewModels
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

        public async Task<bool> CreateReviewAsync(CreateReviewDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/review", model);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<UserReviewDto>> GetUserReviewsAsync()
        {
            var response = await _httpClient.GetAsync("api/review/my");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<UserReviewDto>>() ?? new List<UserReviewDto>();
        }

        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            var response = await _httpClient.DeleteAsync($"api/review/{reviewId}");
            return response.IsSuccessStatusCode;
        }
    }
}