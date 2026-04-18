namespace TodoApp.API.DTOs;

/// <summary>
/// Request DTO for creating a new todo.
/// </summary>
public class CreateTodoRequest
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string Priority { get; set; } = "Medium";
    public DateTime? DueDate { get; set; }
}
