using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ShieldAuth.Data;
using ShieldAuth.Models;

namespace ShieldAuth.Services;

public class BruteForceProtection : IBruteForceProtection
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;
    private const int MaxAttempts = 5;
    private const int LockoutMinutes = 15;
    private const int CacheExpirationMinutes = 15;

    public BruteForceProtection(ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<bool> IsBlockedAsync(string username)
    {
        var cacheKey = $"blocked_{username}";
        if (_cache.TryGetValue(cacheKey, out bool cachedBlocked))
        {
            return cachedBlocked;
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user == null) return false;

        var isBlocked = user.LockedUntil.HasValue && user.LockedUntil > DateTime.UtcNow;
        
        _cache.Set(cacheKey, isBlocked, TimeSpan.FromMinutes(CacheExpirationMinutes));
        
        return isBlocked;
    }

    public async Task RecordFailedAttemptAsync(string username)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user == null) return;

        user.FailedLoginAttempts++;
        if (user.FailedLoginAttempts >= MaxAttempts)
        {
            user.LockedUntil = DateTime.UtcNow.AddMinutes(LockoutMinutes);
        }

        await _context.SaveChangesAsync();
        
        var cacheKey = $"blocked_{username}";
        _cache.Set(cacheKey, user.LockedUntil > DateTime.UtcNow, TimeSpan.FromMinutes(CacheExpirationMinutes));
    }

    public async Task ResetAttemptsAsync(string username)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user == null) return;

        user.FailedLoginAttempts = 0;
        user.LockedUntil = null;
        await _context.SaveChangesAsync();
        
        var cacheKey = $"blocked_{username}";
        _cache.Remove(cacheKey);
    }
}
