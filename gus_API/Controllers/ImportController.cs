using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace gus_API.Controllers
{
    [Authorize(Roles = "Admin")] 
    [ApiController]
    [Route("api/[controller]")]
    public class ImportController : ControllerBase
    {
        private readonly ImportService _importService;

        public ImportController(ImportService importService)
        {
            _importService = importService;
        }

        [HttpPost("csv")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> ImportCsv([FromForm] IFormFile file, [FromQuery] string table)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл не загружен");

            if (string.IsNullOrEmpty(table))
                return BadRequest("Не указано имя таблицы");

            await _importService.ImportCsvAsync(table, file);
            return Ok(new { message = $"Данные импортированы в таблицу {table}" });
        }

        [HttpPost("sql")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> ImportSql([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл не загружен");

            await _importService.ImportSqlAsync(file);
            return Ok(new { message = "SQL-файл успешно импортирован" });
        }
    }

}
