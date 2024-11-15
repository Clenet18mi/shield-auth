using Microsoft.EntityFrameworkCore;
using ShieldAuth.Data;
using ShieldAuth.Models;

namespace ShieldAuth.Services;

public class PermissionService : IPermissionService
{
    private readonly ApplicationDbContext _context;

    public PermissionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HasPermissionAsync(int userId, string resource, string action)
    {
        var user = await _context.Users
            .Include(u => u.Permissions)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return false;

        return user.Permissions.Any(p => 
            p.Resource.Equals(resource, StringComparison.OrdinalIgnoreCase) &&
            p.Action.Equals(action, StringComparison.OrdinalIgnoreCase));
    }

    public async Task AssignPermissionAsync(int userId, int permissionId)
    {
        var user = await _context.Users
            .Include(u => u.Permissions)
            .FirstOrDefaultAsync(u => u.Id == userId);

        var permission = await _context.Permissions.FindAsync(permissionId);

        if (user == null || permission == null) return;

        if (!user.Permissions.Contains(permission))
        {
            user.Permissions.Add(permission);
            await _context.SaveChangesAsync();
        }
    }

    public async Task RevokePermissionAsync(int userId, int permissionId)
    {
        var user = await _context.Users
            .Include(u => u.Permissions)
            .FirstOrDefaultAsync(u => u.Id == userId);

        var permission = await _context.Permissions.FindAsync(permissionId);

        if (user == null || permission == null) return;

        if (user.Permissions.Contains(permission))
        {
            user.Permissions.Remove(permission);
            await _context.SaveChangesAsync();
        }
    }
}
