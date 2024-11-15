using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShieldAuth.Models;
using ShieldAuth.Services;

namespace ShieldAuth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IBruteForceProtection _bruteForceProtection;

    public AuthController(IAuthService authService, IBruteForceProtection bruteForceProtection)
    {
        _authService = authService;
        _bruteForceProtection = bruteForceProtection;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (await _bruteForceProtection.IsBlockedAsync(request.Username))
        {
            return Unauthorized(new { message = "Account temporarily locked due to too many failed attempts" });
        }

        var result = await _authService.LoginAsync(request.Username, request.Password, HttpContext.Connection.RemoteIpAddress?.ToString());
        if (result == null)
        {
            await _bruteForceProtection.RecordFailedAttemptAsync(request.Username);
            return Unauthorized(new { message = "Invalid credentials" });
        }

        await _bruteForceProtection.ResetAttemptsAsync(request.Username);
        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = await _authService.RegisterAsync(request.Username, request.Email, request.Password);
        return Ok(new { message = "User registered successfully", userId = user.Id });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var result = await _authService.RefreshTokenAsync(request.RefreshToken);
        if (result == null)
        {
            return Unauthorized(new { message = "Invalid or expired refresh token" });
        }
        return Ok(result);
    }

    [HttpPost("revoke")]
    [Authorize]
    public async Task<IActionResult> RevokeToken([FromBody] RefreshTokenRequest request)
    {
        var success = await _authService.RevokeTokenAsync(request.RefreshToken);
        return Ok(new { success });
    }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}
