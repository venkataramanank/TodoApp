using Microsoft.EntityFrameworkCore;
using TodoApp.API.Data;
using TodoApp.API.DTOs;
using TodoApp.API.Models;

namespace TodoApp.API.Services;

/// <summary>
/// Implementation of todo business logic.
/// </summary>
public class TodoService : ITodoService
{
    private readonly AppDbContext _context;

    public TodoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TodoDto?> GetTodoByIdAsync(Guid userId, Guid todoId)
    {
        var todo = await _context.Todos
            .Where(t => t.TodoId == todoId && t.UserId == userId)
            .FirstOrDefaultAsync();

        return todo == null ? null : MapToDto(todo);
    }

    public async Task<PaginatedResponse<TodoDto>> GetTodosAsync(
        Guid userId,
        int pageNumber = 1,
        int pageSize = 10,
        bool? isComplete = null,
        string? priority = null,
        string? sortBy = "createdAt")
    {
        // Validate pagination
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100; // Max page size

        var query = _context.Todos
            .Where(t => t.UserId == userId)
            .AsQueryable();

        // Filter by completion status
        if (isComplete.HasValue)
        {
            query = query.Where(t => t.IsComplete == isComplete.Value);
        }

        // Filter by priority
        if (!string.IsNullOrEmpty(priority) && Enum.TryParse<Priority>(priority, ignoreCase: true, out var priorityEnum))
        {
            query = query.Where(t => t.Priority == priorityEnum);
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Sort
        query = sortBy?.ToLower() switch
        {
            "duedate" => query.OrderBy(t => t.DueDate),
            "priority" => query.OrderByDescending(t => t.Priority),
            "title" => query.OrderBy(t => t.Title),
            _ => query.OrderByDescending(t => t.CreatedAt) // Default: newest first
        };

        // Paginate
        var todos = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = todos.Select(MapToDto).ToList();

        return new PaginatedResponse<TodoDto>
        {
            Items = dtos,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<TodoDto> CreateTodoAsync(Guid userId, CreateTodoRequest request)
    {
        // Verify user exists
        var userExists = await _context.Users.AnyAsync(u => u.UserId == userId);
        if (!userExists)
        {
            throw new InvalidOperationException("User not found.");
        }

        var priorityEnum = Enum.TryParse<Priority>(request.Priority ?? "Medium", ignoreCase: true, out var p)
            ? p
            : Priority.Medium;

        var todo = new Todo
        {
            TodoId = Guid.NewGuid(),
            UserId = userId,
            Title = request.Title,
            Description = request.Description,
            Priority = priorityEnum,
            DueDate = request.DueDate,
            IsComplete = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();

        return MapToDto(todo);
    }

    public async Task<TodoDto> UpdateTodoAsync(Guid userId, Guid todoId, UpdateTodoRequest request)
    {
        var todo = await _context.Todos
            .Where(t => t.TodoId == todoId && t.UserId == userId)
            .FirstOrDefaultAsync();

        if (todo == null)
        {
            throw new KeyNotFoundException("Todo not found.");
        }

        if (!string.IsNullOrEmpty(request.Title))
            todo.Title = request.Title;

        if (request.Description != null)
            todo.Description = request.Description;

        if (request.IsComplete.HasValue)
            todo.IsComplete = request.IsComplete.Value;

        if (!string.IsNullOrEmpty(request.Priority) && 
            Enum.TryParse<Priority>(request.Priority, ignoreCase: true, out var priorityEnum))
            todo.Priority = priorityEnum;

        if (request.ClearDueDate == true)
        {
            todo.DueDate = null;
        }
        else if (request.DueDate.HasValue)
        {
            todo.DueDate = request.DueDate.Value;
        }

        todo.UpdatedAt = DateTime.UtcNow;

        _context.Todos.Update(todo);
        await _context.SaveChangesAsync();

        return MapToDto(todo);
    }

    public async Task<bool> DeleteTodoAsync(Guid userId, Guid todoId)
    {
        var todo = await _context.Todos
            .Where(t => t.TodoId == todoId && t.UserId == userId)
            .FirstOrDefaultAsync();

        if (todo == null)
        {
            return false;
        }

        _context.Todos.Remove(todo);
        await _context.SaveChangesAsync();

        return true;
    }

    private static TodoDto MapToDto(Todo todo)
    {
        return new TodoDto
        {
            TodoId = todo.TodoId,
            UserId = todo.UserId,
            Title = todo.Title,
            Description = todo.Description,
            IsComplete = todo.IsComplete,
            Priority = todo.Priority.ToString(),
            DueDate = todo.DueDate,
            CreatedAt = todo.CreatedAt,
            UpdatedAt = todo.UpdatedAt
        };
    }
}
