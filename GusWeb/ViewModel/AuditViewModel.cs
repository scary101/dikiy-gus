
using System.Net.Http.Json;

namespace GusWeb.Client.ViewModels
{
    public class AuditViewModel
    {
        private readonly HttpClient _httpClient;
        

        public AuditViewModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
           
        }

        public async Task<List<AuditLog>> GetAuditLogsAsync(string? tableName = null)
        {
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