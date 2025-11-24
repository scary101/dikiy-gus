using System.Diagnostics;

namespace gus_API.Service
{
    public class BackupService
    {
        private readonly string _dbName = "gus_db";
        private readonly string _dbUser = "postgres";
        private readonly string _dbHost = "localhost";
        private readonly string _dbPassword = "1234";
        private readonly UserService _userService;

        public BackupService(UserService userService)
        {
            _userService = userService;
        }

        public async Task<byte[]> CreateBackupAsync()
        { 

            var backupPath = Path.GetTempFileName();

            var startInfo = new ProcessStartInfo
            {
                FileName = "pg_dump", 
                Arguments = $"-U {_dbUser} -h {_dbHost} -F c -b -v -f \"{backupPath}\" {_dbName}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            startInfo.EnvironmentVariables["PGPASSWORD"] = _dbPassword;


            using var process = new Process { StartInfo = startInfo };
            process.Start();

            string stdOut = await process.StandardOutput.ReadToEndAsync();
            string stdErr = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
                throw new InvalidOperationException($"pg_dump failed: {stdErr}");

            var bytes = await File.ReadAllBytesAsync(backupPath);

            File.Delete(backupPath);
            return bytes;
        }


        public async Task RestoreBackupAsync(IFormFile backupFile)
        {
            _userService.CheckAdmin();
            var tempPath = Path.GetTempFileName();
            try
            {
                await using var stream = File.Create(tempPath);
                await backupFile.CopyToAsync(stream);

                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "pg_restore",
                        Arguments = $"-U {_dbUser} -h {_dbHost} -d {_dbName} -v \"{tempPath}\"",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        Environment =
            {
                ["PGPASSWORD"] = "super"
            }
                    }
                };

                process.Start();
                await process.WaitForExitAsync();
            }
            finally
            {
                File.Delete(tempPath);
            }

        }
    }

}
