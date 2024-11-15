namespace ShieldAuth.Services;

public interface IAuthService
{
    Task<AuthResult?> LoginAsync(string username, string password, string? ipAddress = null);
    Task<User> RegisterAsync(string username, string email, string password);
    Task<AuthResult?> RefreshTokenAsync(string refreshToken);
    Task<bool> RevokeTokenAsync(string refreshToken);
}

public class AuthResult
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public User User { get; set; } = null!;
}
