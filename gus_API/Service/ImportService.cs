using Npgsql;
using Microsoft.Extensions.Configuration;
using NpgsqlTypes;
using gus_API.Service;

public class ImportService
{
    private readonly string _connectionString;
    private readonly UserService _userService;

    public ImportService(IConfiguration config, UserService userService)
    {
        _connectionString = config.GetConnectionString("DefaultConnection");
        _userService = userService;
    }

    public async Task ImportCsvAsync(string tableName, IFormFile file)
    {
        await _userService.CheckAdmin();
        var tempPath = Path.GetTempFileName();
        await using (var stream = File.Create(tempPath))
        {
            await file.CopyToAsync(stream);
        }

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            await using (var writer = await connection.BeginTextImportAsync(
                    $"COPY {tableName} FROM STDIN WITH (FORMAT csv, HEADER true)"
                ))
            {
                using var reader = new StreamReader(tempPath);

                while (!reader.EndOfStream)
                {
                    var line = await reader.ReadLineAsync();
                    if (line != null)
                        await writer.WriteLineAsync(line);
                }
            }

            await transaction.CommitAsync();

        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw new InvalidOperationException($"Ошибка импорта CSV: {ex.Message}", ex);
        }
    }

    public async Task ImportSqlAsync(IFormFile file)
    {
        await _userService.CheckAdmin();
        var tempPath = Path.GetTempFileName();
        await using (var stream = File.Create(tempPath))
        {
            await file.CopyToAsync(stream);
        }

        var sql = await File.ReadAllTextAsync(tempPath);

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            await using var command = new NpgsqlCommand(sql, connection, transaction);
            await command.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw new InvalidOperationException($"Ошибка импорта SQL: {ex.Message}", ex);
        }
    }
}
