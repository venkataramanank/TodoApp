namespace TodoApp.API.DTOs;

/// <summary>
/// Request DTO for updating a todo.
/// </summary>
public class UpdateTodoRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Priority { get; set; }
    public bool? IsComplete { get; set; }
    public DateTime? DueDate { get; set; }
    public bool? ClearDueDate { get; set; }
}
