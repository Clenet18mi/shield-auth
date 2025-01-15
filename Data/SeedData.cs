using Microsoft.EntityFrameworkCore;
using ShieldAuth.Data;
using ShieldAuth.Models;
using System.Security.Cryptography;
using System.Text;

namespace ShieldAuth.Data;

public static class SeedData
{
    public static void Seed(ApplicationDbContext context)
    {
        if (context.Users.Any())
        {
            return; // Database already seeded
        }

        // Create permissions
        var permissions = new[]
        {
            new Permission { Name = "users.read", Resource = "users", Action = "read" },
            new Permission { Name = "users.write", Resource = "users", Action = "write" },
            new Permission { Name = "users.delete", Resource = "users", Action = "delete" },
            new Permission { Name = "admin.all", Resource = "*", Action = "*" },
        };

        context.Permissions.AddRange(permissions);
        context.SaveChanges();

        // Create users
        var admin = new User
        {
            Username = "admin",
            Email = "admin@shield-auth.com",
            PasswordHash = HashPassword("admin123"),
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            Permissions = new List<Permission> { permissions[3] } // admin.all
        };

        var user1 = new User
        {
            Username = "john_doe",
            Email = "john.doe@example.com",
            PasswordHash = HashPassword("password123"),
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            Permissions = new List<Permission> { permissions[0] } // users.read
        };

        var user2 = new User
        {
            Username = "jane_smith",
            Email = "jane.smith@example.com",
            PasswordHash = HashPassword("password123"),
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            Permissions = new List<Permission> { permissions[0], permissions[1] } // users.read, users.write
        };

        context.Users.AddRange(admin, user1, user2);
        context.SaveChanges();
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }
}
