using TodoApp.API.DTOs;
using TodoApp.API.Models;

namespace TodoApp.API.Services;

/// <summary>
/// Interface for todo business logic.
/// </summary>
public interface ITodoService
{
    Task<TodoDto?> GetTodoByIdAsync(Guid userId, Guid todoId);
    Task<PaginatedResponse<TodoDto>> GetTodosAsync(
        Guid userId,
        int pageNumber = 1,
        int pageSize = 10,
        bool? isComplete = null,
        string? priority = null,
        string? sortBy = "createdAt");
    Task<TodoDto> CreateTodoAsync(Guid userId, CreateTodoRequest request);
    Task<TodoDto> UpdateTodoAsync(Guid userId, Guid todoId, UpdateTodoRequest request);
    Task<bool> DeleteTodoAsync(Guid userId, Guid todoId);
}
