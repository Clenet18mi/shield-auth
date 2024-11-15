namespace ShieldAuth.Services;

public interface IAuditLogService
{
    Task LogAsync(int? userId, string action, string resource, string? details, string? ipAddress);
    Task<List<AuditLog>> GetLogsAsync(int? userId = null, int page = 1, int pageSize = 50);
}
