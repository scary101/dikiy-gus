using gus_API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace gus_API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class BackupController : ControllerBase
    {
        private readonly BackupService _backupService;

        public BackupController(BackupService backupService)
        {
            _backupService = backupService;
        }

        [HttpGet("download")]
        public async Task<IActionResult> DownloadBackup()
        {
            var bytes = await _backupService.CreateBackupAsync();
            return File(bytes, "application/octet-stream", "backup.backup");
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> UploadBackup([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл не выбран");

            await _backupService.RestoreBackupAsync(file);
            return Ok(new { message = "База восстановлена" });
        }
    }
}
