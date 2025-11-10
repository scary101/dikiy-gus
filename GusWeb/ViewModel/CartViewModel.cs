
using GusWeb.Models.DTOs.ProductDTOs.ProductCardDTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModel
{
    public class CartViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public CartViewModel(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        /// <summary>Добавляет токен авторизации в заголовки HTTP-запроса</summary>
        private async Task AddAuthHeaderAsync()
        {
            var token = await _authService.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        /// <summary>Добавляет товар в корзину</summary>
        public async Task<bool> AddToCartAsync(int productId)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PostAsync($"api/cart/add/{productId}", null);
            return response.IsSuccessStatusCode;
        }

        /// <summary>Уменьшает количество товара в корзине на 1</summary>
        public async Task<bool> MinusCartAsync(int productId)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.PutAsync($"api/cart/minus/{productId}", null);
            return response.IsSuccessStatusCode;
        }

        /// <summary>Получает список товаров в корзине</summary>
        public async Task<List<CartCardDto>> GetCartAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/cart");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<CartCardDto>>() ?? new List<CartCardDto>();
        }

        /// <summary>Получает итоговую сумму корзины</summary>
        public async Task<decimal> GetCartTotalAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/cart/total");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<decimal>();
        }

        /// <summary>Удаляет товар из корзины</summary>
        public async Task<bool> RemoveCartItemAsync(int productId)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.DeleteAsync($"api/cart/{productId}");
            return response.IsSuccessStatusCode;
        }

        /// <summary>Очищает всю корзину</summary>
        public async Task<bool> ClearCartAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.DeleteAsync("api/cart/clear");
            return response.IsSuccessStatusCode;
        }
    }
}