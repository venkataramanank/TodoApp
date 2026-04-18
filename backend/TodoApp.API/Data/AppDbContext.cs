using Microsoft.EntityFrameworkCore;
using TodoApp.API.Models;

namespace TodoApp.API.Data;

/// <summary>
/// Entity Framework Core DbContext for the TodoApp.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Todo> Todos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User Configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.UserId);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
            entity.Property(u => u.Name).IsRequired().HasMaxLength(255);
            entity.Property(u => u.CreatedAt).IsRequired();
            
            entity.HasMany(u => u.Todos)
                .WithOne(t => t.User)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Todo Configuration
        modelBuilder.Entity<Todo>(entity =>
        {
            entity.HasKey(t => t.TodoId);
            entity.Property(t => t.UserId).IsRequired();
            entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
            entity.Property(t => t.Description).HasMaxLength(2000);
            entity.Property(t => t.IsComplete).IsRequired();
            entity.Property(t => t.Priority).IsRequired();
            entity.Property(t => t.CreatedAt).IsRequired();
            entity.Property(t => t.UpdatedAt).IsRequired();
            
            entity.HasIndex(t => t.UserId);
            entity.HasIndex(t => new { t.UserId, t.IsComplete });
        });

        // Seed default user with static data for reproducible migrations
        var defaultUserId = new Guid("00000000-0000-0000-0000-000000000001");
        modelBuilder.Entity<User>().HasData(new User
        {
            UserId = defaultUserId,
            Email = "user@example.com",
            Name = "Default User",
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<Todo>().HasData(
            new Todo
            {
                TodoId = new Guid("00000000-0000-0000-0000-000000000011"),
                UserId = defaultUserId,
                Title = "Finish the Todo app",
                Description = "Complete the backend and frontend implementation with list, create, update, and delete flows.",
                IsComplete = false,
                Priority = Priority.High,
                DueDate = new DateTime(2026, 4, 30, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Todo
            {
                TodoId = new Guid("00000000-0000-0000-0000-000000000012"),
                UserId = defaultUserId,
                Title = "Review UX interactions",
                Description = "Verify that filtering, pagination, and mutation feedback work smoothly in the UI.",
                IsComplete = false,
                Priority = Priority.Medium,
                DueDate = new DateTime(2026, 5, 5, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Todo
            {
                TodoId = new Guid("00000000-0000-0000-0000-000000000013"),
                UserId = defaultUserId,
                Title = "Write descriptive commit messages",
                Description = "Document each major change and keep the project history easy to inspect.",
                IsComplete = true,
                Priority = Priority.Low,
                DueDate = new DateTime(2026, 4, 10, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 4, 5, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
