
using GusWeb.Models.DTOs.ReviewDTOs;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class ReviewViewModel
    {
        private readonly HttpClient _httpClient;
        

        public ReviewViewModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
           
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