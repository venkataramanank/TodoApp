using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TodoApp.API.Data;
using TodoApp.API.Models;

namespace TodoApp.API.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var serviceProvider = services.BuildServiceProvider();

            using var scope = serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
            SeedDatabase(db);
        });
    }

    private static void SeedDatabase(AppDbContext db)
    {
        // The model already seeds the default user and sample todos via OnModelCreating.
        // When using EnsureCreated, the in-memory database includes that seeded data.
        var secondUserId = new Guid("00000000-0000-0000-0000-000000000002");
        if (!db.Users.Any(u => u.UserId == secondUserId))
        {
            db.Users.Add(new User
            {
                UserId = secondUserId,
                Email = "second-user@example.com",
                Name = "Second User",
                CreatedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
            });
            db.SaveChanges();
        }
    }
}
