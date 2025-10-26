using gus_API.Models;
using gus_API.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace gus_API.Service
{
    public class AuditService
    {
        private readonly AppDbContext _context;
        private readonly UserService _userService;

        public AuditService(AppDbContext context, UserService userService)
        {
            _context = context;
            _userService = userService;
        }

        public async Task<List<AuditLog>> GetLogsAsync(string tableName = null)
        {
            await _userService.CheckAdmin();
            var query = _context.AuditLogs.AsQueryable();

            if (!string.IsNullOrEmpty(tableName))
            {
                query = query.Where(x => x.TableName == tableName);
            }

            return await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
        }
    }
}
