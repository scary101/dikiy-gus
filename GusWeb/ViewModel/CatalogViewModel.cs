
using GusWeb.Models.DTOs.ProductDTOs;
using GusWeb.Models.DTOs.ProductDTOs.ProductCardDTOs;
using GusWeb.Models.DTOs.CategoryDTOs;
using System;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class CatalogViewModel
    {
        private readonly HttpClient _httpClient;
        
        public List<ProductCardDto> Products { get; set; } = new();
        public bool IsLoading { get; set; } = false;
        public bool HasMoreData { get; set; } = true;
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? CurrentSearchQuery { get; set; }
        public string? CurrentSortBy { get; set; } = "id";
        public int? CurrentCategoryId { get; set; }
        public int? CurrentEntrepreneurId { get; set; }

        public CatalogViewModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ProductCardDto>> GetMainPageCardsAsync(int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/catalog/main?pageNumber={pageNumber}&pageSize={pageSize}");
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<ProductCardDto>>();
                return result ?? new List<ProductCardDto>();
            }
            catch (Exception)
            {
                // В случае ошибки возвращаем пустой список
                return new List<ProductCardDto>();
            }
        }

        public async Task LoadInitialProductsAsync()
        {
            if (IsLoading) return;
            
            IsLoading = true;
            CurrentPage = 1;
            Products.Clear();
            HasMoreData = true;
            
            try
            {
                var newProducts = await GetMainPageCardsAsync(CurrentPage, PageSize);
                
                // Если товары получены
                if (newProducts != null && newProducts.Count > 0)
                {
                    Products.AddRange(newProducts);
                    
                    // Если получено меньше товаров, чем размер страницы, больше данных нет
                    if (newProducts.Count < PageSize)
                    {
                        HasMoreData = false;
                    }
                }
                else
                {
                    // Если товары не получены или список пуст, больше данных нет
                    HasMoreData = false;
                }
            }
            catch (Exception)
            {
                // В случае ошибки прекращаем подгрузку
                HasMoreData = false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task LoadMoreProductsAsync()
        {
            if (IsLoading || !HasMoreData) return;
            
            IsLoading = true;
            CurrentPage++;
            
            try
            {
                var newProducts = await GetMainPageCardsAsync(CurrentPage, PageSize);
                
                // Если товары получены
                if (newProducts != null && newProducts.Count > 0)
                {
                    Products.AddRange(newProducts);
                    
                    // Если получено меньше товаров, чем размер страницы, больше данных нет
                    if (newProducts.Count < PageSize)
                    {
                        HasMoreData = false;
                    }
                }
                else
                {
                    // Если товары не получены или список пуст, больше данных нет
                    HasMoreData = false;
                }
            }
            catch (Exception)
            {
                // В случае ошибки прекращаем подгрузку
                HasMoreData = false;
            }
            finally
            {
                IsLoading = false;
            }
        }


        public async Task<List<ProductCardDto>> GetByCategoryAsync(int categoryId, int page = 1, int pageSize = 20, string? filter = null, string sortBy = "id")
        {
            try
            {
                var query = $"api/catalog/category/{categoryId}?page={page}&pageSize={pageSize}&sortBy={Uri.EscapeDataString(sortBy)}";
                if (!string.IsNullOrEmpty(filter))
                {
                    query += $"&filter={Uri.EscapeDataString(filter)}";
                }
                var response = await _httpClient.GetAsync(query);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<ProductCardDto>>() ?? new List<ProductCardDto>();
            }
            catch (Exception)
            {
                return new List<ProductCardDto>();
            }
        }

        public async Task<List<ProductCardDto>> GetByQueryAsync(string query, int page = 1, int pageSize = 20, string sortBy = "id")
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/catalog/search?query={Uri.EscapeDataString(query)}&page={page}&pageSize={pageSize}&sortBy={Uri.EscapeDataString(sortBy)}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<ProductCardDto>>() ?? new List<ProductCardDto>();
            }
            catch (Exception)
            {
                return new List<ProductCardDto>();
            }
        }

        public async Task SearchInitialProductsAsync(string query, string sortBy = "id")
        {
            if (IsLoading || string.IsNullOrWhiteSpace(query)) return;

            IsLoading = true;
            CurrentPage = 1;
            Products.Clear();
            HasMoreData = true;
            CurrentSearchQuery = query;
            CurrentSortBy = sortBy;

            try
            {
                var newProducts = await GetByQueryAsync(query, CurrentPage, PageSize, sortBy);

                if (newProducts != null && newProducts.Count > 0)
                {
                    Products.AddRange(newProducts);

                    if (newProducts.Count < PageSize)
                    {
                        HasMoreData = false;
                    }
                }
                else
                {
                    HasMoreData = false;
                }
            }
            catch (Exception)
            {
                HasMoreData = false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task SearchMoreProductsAsync()
        {
            if (IsLoading || !HasMoreData || string.IsNullOrWhiteSpace(CurrentSearchQuery)) return;

            IsLoading = true;
            CurrentPage++;

            try
            {
                var newProducts = await GetByQueryAsync(CurrentSearchQuery, CurrentPage, PageSize, CurrentSortBy ?? "id");

                if (newProducts != null && newProducts.Count > 0)
                {
                    Products.AddRange(newProducts);

                    if (newProducts.Count < PageSize)
                    {
                        HasMoreData = false;
                    }
                }
                else
                {
                    HasMoreData = false;
                }
            }
            catch (Exception)
            {
                HasMoreData = false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<ProductCardEpDto> GetByEntrepreneurAsync(int epId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/catalog/entrepreneur/{epId}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<ProductCardEpDto>() ?? new ProductCardEpDto();
            }
            catch (Exception)
            {
                return new ProductCardEpDto();
            }
        }

        public async Task<List<ProductCardDto>> GetProductsByEntrepreneurAsync(int epId, int page = 1, int pageSize = 20, string sortBy = "id")
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/catalog/entrepreneur/{epId}/products?page={page}&pageSize={pageSize}&sortBy={Uri.EscapeDataString(sortBy)}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<ProductCardDto>>() ?? new List<ProductCardDto>();
                }
            }
            catch (Exception)
            {
            }

            // Fallback: если нет отдельного endpoint для пагинации, используем основной метод
            try
            {
                var epData = await GetByEntrepreneurAsync(epId);
                return epData?.Products ?? new List<ProductCardDto>();
            }
            catch (Exception)
            {
                return new List<ProductCardDto>();
            }
        }

        public async Task LoadInitialProductsByEntrepreneurAsync(int epId, string sortBy = "id")
        {
            if (IsLoading) return;

            IsLoading = true;
            CurrentPage = 1;
            Products.Clear();
            HasMoreData = true;
            CurrentEntrepreneurId = epId;
            CurrentSortBy = sortBy;
            CurrentSearchQuery = null;
            CurrentCategoryId = null;

            try
            {
                var newProducts = await GetProductsByEntrepreneurAsync(epId, CurrentPage, PageSize, sortBy);

                if (newProducts != null && newProducts.Count > 0)
                {
                    Products.AddRange(newProducts);

                    if (newProducts.Count < PageSize)
                    {
                        HasMoreData = false;
                    }
                }
                else
                {
                    HasMoreData = false;
                }
            }
            catch (Exception)
            {
                HasMoreData = false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task LoadMoreProductsByEntrepreneurAsync()
        {
            if (IsLoading || !HasMoreData || !CurrentEntrepreneurId.HasValue) return;

            IsLoading = true;
            CurrentPage++;

            try
            {
                var newProducts = await GetProductsByEntrepreneurAsync(CurrentEntrepreneurId.Value, CurrentPage, PageSize, CurrentSortBy ?? "id");

                if (newProducts != null && newProducts.Count > 0)
                {
                    Products.AddRange(newProducts);

                    if (newProducts.Count < PageSize)
                    {
                        HasMoreData = false;
                    }
                }
                else
                {
                    HasMoreData = false;
                }
            }
            catch (Exception)
            {
                HasMoreData = false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<ProductDetailDto> GetProductDetailsAsync(int productId)
        {
            var response = await _httpClient.GetAsync($"api/catalog/{productId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductDetailDto>() ?? new ProductDetailDto();
        }

        // Методы для работы с категориями
        public async Task<List<CategoryDto>> GetParentCategoriesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/catalog/categories/parent");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
                }
            }
            catch (Exception)
            {
                // Если API недоступен, пробуем альтернативный путь
            }

            // Пробуем альтернативный API (если первый не работает)
            try
            {
                var response = await _httpClient.GetAsync("api/categories/getparent");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
            }
            catch (Exception)
            {
                return new List<CategoryDto>();
            }
        }

        public async Task<List<CategoryDto>> GetSubCategoriesAsync(int parentId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/catalog/categories/sub/{parentId}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
                }
            }
            catch (Exception)
            {
            }

            try
            {
                var response = await _httpClient.GetAsync($"api/categories/getsub/{parentId}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
            }
            catch (Exception)
            {
                return new List<CategoryDto>();
            }
        }

        public async Task LoadInitialProductsByCategoryAsync(int categoryId, string sortBy = "id")
        {
            if (IsLoading) return;

            IsLoading = true;
            CurrentPage = 1;
            Products.Clear();
            HasMoreData = true;
            CurrentCategoryId = categoryId;
            CurrentSortBy = sortBy;
            CurrentSearchQuery = null;

            try
            {
                var newProducts = await GetByCategoryAsync(categoryId, CurrentPage, PageSize, null, sortBy);

                if (newProducts != null && newProducts.Count > 0)
                {
                    Products.AddRange(newProducts);

                    if (newProducts.Count < PageSize)
                    {
                        HasMoreData = false;
                    }
                }
                else
                {
                    HasMoreData = false;
                }
            }
            catch (Exception)
            {
                HasMoreData = false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task LoadMoreProductsByCategoryAsync()
        {
            if (IsLoading || !HasMoreData || !CurrentCategoryId.HasValue) return;

            IsLoading = true;
            CurrentPage++;

            try
            {
                var newProducts = await GetByCategoryAsync(CurrentCategoryId.Value, CurrentPage, PageSize, null, CurrentSortBy ?? "id");

                if (newProducts != null && newProducts.Count > 0)
                {
                    Products.AddRange(newProducts);

                    if (newProducts.Count < PageSize)
                    {
                        HasMoreData = false;
                    }
                }
                else
                {
                    HasMoreData = false;
                }
            }
            catch (Exception)
            {
                HasMoreData = false;
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}