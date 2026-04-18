using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TodoApp.API.DTOs;
using TodoApp.API.Services;

namespace TodoApp.API.Controllers;

/// <summary>
/// API endpoints for managing todos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;
    private readonly IValidator<CreateTodoRequest> _createValidator;
    private readonly IValidator<UpdateTodoRequest> _updateValidator;

    public TodosController(
        ITodoService todoService,
        IValidator<CreateTodoRequest> createValidator,
        IValidator<UpdateTodoRequest> updateValidator)
    {
        _todoService = todoService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Get all todos for the authenticated user with pagination and filtering.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<TodoDto>>> GetTodos(
        [FromHeader(Name = "X-User-Id")] string? userId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? isComplete = null,
        [FromQuery] string? priority = null,
        [FromQuery] string? sortBy = "createdAt")
    {
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userIdGuid))
        {
            return BadRequest(new ErrorResponse
            {
                Message = "Invalid or missing X-User-Id header.",
                Code = "INVALID_USER_ID",
                StatusCode = 400
            });
        }

        var result = await _todoService.GetTodosAsync(userIdGuid, pageNumber, pageSize, isComplete, priority, sortBy);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific todo by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TodoDto>> GetTodoById(
        [FromHeader(Name = "X-User-Id")] string? userId,
        Guid id)
    {
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userIdGuid))
        {
            return BadRequest(new ErrorResponse
            {
                Message = "Invalid or missing X-User-Id header.",
                Code = "INVALID_USER_ID",
                StatusCode = 400
            });
        }

        var todo = await _todoService.GetTodoByIdAsync(userIdGuid, id);
        if (todo == null)
        {
            return NotFound(new ErrorResponse
            {
                Message = "Todo not found.",
                Code = "NOT_FOUND",
                StatusCode = 404
            });
        }

        return Ok(todo);
    }

    /// <summary>
    /// Create a new todo.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TodoDto>> CreateTodo(
        [FromHeader(Name = "X-User-Id")] string? userId,
        [FromBody] CreateTodoRequest request)
    {
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userIdGuid))
        {
            return BadRequest(new ErrorResponse
            {
                Message = "Invalid or missing X-User-Id header.",
                Code = "INVALID_USER_ID",
                StatusCode = 400
            });
        }

        // Validate request
        var validationResult = await _createValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await _todoService.CreateTodoAsync(userIdGuid, request);
        return CreatedAtAction(nameof(GetTodoById), new { id = result.TodoId }, result);
    }

    /// <summary>
    /// Update an existing todo.
    /// </summary>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TodoDto>> UpdateTodo(
        [FromHeader(Name = "X-User-Id")] string? userId,
        Guid id,
        [FromBody] UpdateTodoRequest request)
    {
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userIdGuid))
        {
            return BadRequest(new ErrorResponse
            {
                Message = "Invalid or missing X-User-Id header.",
                Code = "INVALID_USER_ID",
                StatusCode = 400
            });
        }

        // Validate request
        var validationResult = await _updateValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await _todoService.UpdateTodoAsync(userIdGuid, id, request);
        return Ok(result);
    }

    /// <summary>
    /// Delete a todo.
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTodo(
        [FromHeader(Name = "X-User-Id")] string? userId,
        Guid id)
    {
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userIdGuid))
        {
            return BadRequest(new ErrorResponse
            {
                Message = "Invalid or missing X-User-Id header.",
                Code = "INVALID_USER_ID",
                StatusCode = 400
            });
        }

        var deleted = await _todoService.DeleteTodoAsync(userIdGuid, id);
        if (!deleted)
        {
            return NotFound(new ErrorResponse
            {
                Message = "Todo not found.",
                Code = "NOT_FOUND",
                StatusCode = 404
            });
        }

        return NoContent();
    }
}
