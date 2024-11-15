using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ShieldAuth.Data;
using ShieldAuth.Models;

namespace ShieldAuth.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IBruteForceProtection _bruteForceProtection;
    private readonly IAuditLogService _auditLogService;

    public AuthService(
        ApplicationDbContext context,
        IConfiguration configuration,
        IBruteForceProtection bruteForceProtection,
        IAuditLogService auditLogService)
    {
        _context = context;
        _configuration = configuration;
        _bruteForceProtection = bruteForceProtection;
        _auditLogService = auditLogService;
    }

    public async Task<AuthResult?> LoginAsync(string username, string password, string? ipAddress = null)
    {
        if (await _bruteForceProtection.IsBlockedAsync(username))
        {
            await _auditLogService.LogAsync(null, "login_failed", "User", $"Blocked login attempt for {username}", ipAddress);
            return null;
        }

        var user = await _context.Users
            .Include(u => u.Permissions)
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user == null || !VerifyPassword(password, user.PasswordHash) || !user.IsActive)
        {
            await _bruteForceProtection.RecordFailedAttemptAsync(username);
            await _auditLogService.LogAsync(user?.Id, "login_failed", "User", $"Failed login for {username}", ipAddress);
            return null;
        }

        await _bruteForceProtection.ResetAttemptsAsync(username);
        user.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _auditLogService.LogAsync(user.Id, "login_success", "User", $"Successful login for {username}", ipAddress);

        return GenerateTokens(user);
    }

    public async Task<User> RegisterAsync(string username, string email, string password)
    {
        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = HashPassword(password),
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        
        await _auditLogService.LogAsync(user.Id, "user_created", "User", $"User {username} registered", null);
        
        return user;
    }

    public async Task<AuthResult?> RefreshTokenAsync(string refreshToken)
    {
        var token = await _context.RefreshTokens
            .Include(rt => rt.User)
            .ThenInclude(u => u.Permissions)
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken && !rt.IsRevoked);

        if (token == null || token.ExpiresAt < DateTime.UtcNow)
        {
            return null;
        }

        return GenerateTokens(token.User);
    }

    public async Task<bool> RevokeTokenAsync(string refreshToken)
    {
        var token = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

        if (token == null) return false;

        token.IsRevoked = true;
        await _context.SaveChangesAsync();
        return true;
    }

    private AuthResult GenerateTokens(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Secret"] ?? "default-secret");
        var expiresAt = DateTime.UtcNow.AddHours(1);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("UserId", user.Id.ToString())
        };

        foreach (var permission in user.Permissions)
        {
            claims.Add(new Claim("Permission", $"{permission.Resource}:{permission.Action}"));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var refreshToken = GenerateRefreshToken();

        _context.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        });
        _context.SaveChanges();

        return new AuthResult
        {
            Token = tokenHandler.WriteToken(token),
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = user
        };
    }

    private string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, 12);
    }

    private bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }

    private string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }
}
