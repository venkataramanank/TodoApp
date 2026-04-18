namespace TodoApp.API.DTOs;

/// <summary>
/// Response DTO for a todo item.
/// </summary>
public class TodoDto
{
    public Guid TodoId { get; set; }
    public Guid UserId { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public bool IsComplete { get; set; }
    public string Priority { get; set; } = "Medium";
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
