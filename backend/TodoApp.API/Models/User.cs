namespace TodoApp.API.Models;

/// <summary>
/// Represents a user in the system.
/// </summary>
public class User
{
    public Guid UserId { get; set; }
    public required string Email { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public virtual ICollection<Todo> Todos { get; set; } = new List<Todo>();
}
