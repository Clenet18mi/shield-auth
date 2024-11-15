using Microsoft.EntityFrameworkCore;
using ShieldAuth.Data;
using ShieldAuth.Models;

namespace ShieldAuth.Services;

public class AuditLogService : IAuditLogService
{
    private readonly ApplicationDbContext _context;

    public AuditLogService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(int? userId, string action, string resource, string? details, string? ipAddress)
    {
        var log = new AuditLog
        {
            UserId = userId,
            Action = action,
            Resource = resource,
            Details = details,
            IpAddress = ipAddress,
            CreatedAt = DateTime.UtcNow
        };

        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    public async Task<List<AuditLog>> GetLogsAsync(int? userId = null, int page = 1, int pageSize = 50)
    {
        var query = _context.AuditLogs
            .Include(al => al.User)
            .AsQueryable();

        if (userId.HasValue)
        {
            query = query.Where(al => al.UserId == userId.Value);
        }

        return await query
            .OrderByDescending(al => al.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}
