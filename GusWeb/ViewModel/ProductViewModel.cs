
using GusWeb.Models.DTOs.ProductDTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class ProductViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public ProductViewModel(HttpClient httpClient, IAuthService authService)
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

        /// <summary>Добавляет новый товар</summary>
        public async Task<int?> AddProductAsync(ProductCreateDto model)
        {
            await AddAuthHeaderAsync();
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(model.Name), nameof(model.Name));
            content.Add(new StringContent(model.Description), nameof(model.Description));
            content.Add(new StringContent(model.Price.ToString()), nameof(model.Price));
            content.Add(new StringContent(model.CategoryId.ToString()), nameof(model.CategoryId));
            if (model.IsActive.HasValue)
                content.Add(new StringContent(model.IsActive.ToString()), nameof(model.IsActive));
            if (model.Photo != null)
            {
                var stream = model.Photo.OpenReadStream();
                content.Add(new StreamContent(stream), nameof(model.Photo), model.Photo.Name);
            }
            if (model.Characteristics != null)
            {
                for (int i = 0; i < model.Characteristics.Count; i++)
                {
                    content.Add(new StringContent(model.Characteristics[i].CharacteristicId.ToString()), $"Characteristics[{i}].CharacteristicId");
                    content.Add(new StringContent(model.Characteristics[i].Value), $"Characteristics[{i}].Value");
                }
            }

            var response = await _httpClient.PostAsync("api/product/add", content);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AddProductResponse>();
                return result?.Id;
            }
            return null;
        }

        /// <summary>Обновляет существующий товар</summary>
        public async Task<bool> UpdateProductAsync(int id, ProductCreateDto model)
        {
            await AddAuthHeaderAsync();
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(model.Name), nameof(model.Name));
            content.Add(new StringContent(model.Description), nameof(model.Description));
            content.Add(new StringContent(model.Price.ToString()), nameof(model.Price));
            content.Add(new StringContent(model.CategoryId.ToString()), nameof(model.CategoryId));
            if (model.IsActive.HasValue)
                content.Add(new StringContent(model.IsActive.ToString()), nameof(model.IsActive));
            if (model.Photo != null)
            {
                var stream = model.Photo.OpenReadStream();
                content.Add(new StreamContent(stream), nameof(model.Photo), model.Photo.Name);
            }
            if (model.Characteristics != null)
            {
                for (int i = 0; i < model.Characteristics.Count; i++)
                {
                    content.Add(new StringContent(model.Characteristics[i].CharacteristicId.ToString()), $"Characteristics[{i}].CharacteristicId");
                    content.Add(new StringContent(model.Characteristics[i].Value), $"Characteristics[{i}].Value");
                }
            }

            var response = await _httpClient.PutAsync($"api/product/update/{id}", content);
            return response.IsSuccessStatusCode;
        }

        /// <summary>Получает список всех товаров</summary>
        public async Task<List<ProductListDto>> GetAllProductsAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/product/all");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<ProductListDto>>() ?? new List<ProductListDto>();
        }

        /// <summary>Получает товар по идентификатору</summary>
        public async Task<ProductListDto?> GetProductByIdAsync(int id)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync($"api/product/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductListDto>();
        }

        /// <summary>Получает список товаров текущего предпринимателя</summary>
        public async Task<List<ProductListDto>> GetProductsByEntrepreneurAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/product/byep");
			if (response.StatusCode == System.Net.HttpStatusCode.Forbidden ||
				response.StatusCode == System.Net.HttpStatusCode.NotFound)
			{
				// Нет прав или нет данных — возвращаем пустой список для показа заглушки
				return new List<ProductListDto>();
			}
			response.EnsureSuccessStatusCode();
			return await response.Content.ReadFromJsonAsync<List<ProductListDto>>() ?? new List<ProductListDto>();
        }

        /// <summary>Удаляет товар по идентификатору</summary>
        public async Task<bool> DeleteProductAsync(int id)
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.DeleteAsync($"api/product/delete/{id}");
            return response.IsSuccessStatusCode;
        }
    }

    public class AddProductResponse
    {
        public string Message { get; set; }
        public int Id { get; set; }
    }
}