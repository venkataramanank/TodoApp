namespace TodoApp.API.Models;

/// <summary>
/// Represents a todo/task item.
/// </summary>
public class Todo
{
    public Guid TodoId { get; set; }
    public Guid UserId { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public bool IsComplete { get; set; } = false;
    public Priority Priority { get; set; } = Priority.Medium;
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public virtual User? User { get; set; }
}

/// <summary>
/// Priority levels for todos.
/// </summary>
public enum Priority
{
    Low = 0,
    Medium = 1,
    High = 2
}
