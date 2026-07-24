using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SellerProductAPI.Helpers;
using SellerProductAPI.Models.Entities;

namespace SellerProductAPI.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var adminSeed = scope.ServiceProvider.GetRequiredService<IOptions<AdminSeedSettings>>().Value;

        await db.Database.MigrateAsync();

        if (!await db.Users.AnyAsync(u => u.Role == UserRole.Admin))
        {
            db.Users.Add(new User
            {
                Name = adminSeed.Name,
                Email = adminSeed.Email.ToLowerInvariant(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminSeed.Password),
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow
            });
        }

        if (!await db.Skills.AnyAsync())
        {
            db.Skills.AddRange(
                new[] { "Electronics", "Fashion", "Home & Kitchen", "Groceries", "Sports", "Books", "Toys", "Automotive" }
                    .Select(name => new Skill { Name = name })
            );
        }

        await db.SaveChangesAsync();
    }
}
