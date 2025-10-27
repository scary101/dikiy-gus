
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class AuditViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public AuditViewModel(HttpClient httpClient, IAuthService authService)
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

        public async Task<List<AuditLog>> GetAuditLogsAsync(string? tableName = null)
        {
            await AddAuthHeaderAsync();
            var url = string.IsNullOrEmpty(tableName) ? "api/audit" : $"api/audit?tableName={Uri.EscapeDataString(tableName)}";
            var response = await _httpClient.GetAsync(url);
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException("Access denied: User does not have admin privileges.");
            }
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<AuditLog>>() ?? new List<AuditLog>();
        }
    }
}