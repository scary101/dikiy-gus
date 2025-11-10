using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace GusWeb.Client.ViewModels
{
    public class DataViewModel
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public DataViewModel(HttpClient httpClient, IAuthService authService)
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

        // GET api/data/export/{tableName} -> CSV bytes
        public async Task<byte[]?> ExportTableCsvAsync(string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName)) return null;
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync($"api/data/export/{Uri.EscapeDataString(tableName)}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadAsByteArrayAsync();
        }

        // POST api/data/import/{tableName} with raw CSV content
        public async Task<bool> ImportTableCsvAsync(string tableName, string csvContent)
        {
            if (string.IsNullOrWhiteSpace(tableName)) return false;
            await AddAuthHeaderAsync();
            using var content = new MultipartFormDataContent();
            var bytes = System.Text.Encoding.UTF8.GetBytes(csvContent ?? string.Empty);
            var fileContent = new ByteArrayContent(bytes);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/csv");
            content.Add(fileContent, "file", $"{tableName}.csv");

            var response = await _httpClient.PostAsync($"api/data/import/{Uri.EscapeDataString(tableName)}", content);
            return response.IsSuccessStatusCode;
        }

        // POST api/data/import/{tableName} with IBrowserFile
        public async Task<bool> ImportTableCsvAsync(string tableName, IBrowserFile file)
        {
            if (string.IsNullOrWhiteSpace(tableName) || file == null) return false;
            await AddAuthHeaderAsync();
            using var content = new MultipartFormDataContent();
            await using var stream = file.OpenReadStream(long.MaxValue);
            var streamContent = new StreamContent(stream);
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType ?? "text/csv");
            content.Add(streamContent, "file", file.Name ?? $"{tableName}.csv");

            var response = await _httpClient.PostAsync($"api/data/import/{Uri.EscapeDataString(tableName)}", content);
            return response.IsSuccessStatusCode;
        }

        // POST api/data/sql with raw SQL in body
        public async Task<string?> ExecuteSqlAsync(string sql)
        {
            await AddAuthHeaderAsync();

            var jsonSql = JsonSerializer.Serialize(sql); // <-- ������� �������
            var content = new StringContent(jsonSql, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/data/sql", content);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsStringAsync();
        }

        // GET api/backup/download -> backup file bytes
        public async Task<byte[]?> DownloadBackupAsync()
        {
            await AddAuthHeaderAsync();
            var response = await _httpClient.GetAsync("api/backup/download");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadAsByteArrayAsync();
        }

        // POST api/backup/upload with backup file
        public async Task<bool> RestoreBackupAsync(IBrowserFile file)
        {
            if (file == null) return false;
            await AddAuthHeaderAsync();
            using var content = new MultipartFormDataContent();
            await using var stream = file.OpenReadStream(long.MaxValue);
            var streamContent = new StreamContent(stream);
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType ?? "application/octet-stream");
            content.Add(streamContent, "file", file.Name ?? "backup.backup");

            var response = await _httpClient.PostAsync("api/backup/upload", content);
            return response.IsSuccessStatusCode;
        }

    }
}


