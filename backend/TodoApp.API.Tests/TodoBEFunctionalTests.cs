using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using TodoApp.API.DTOs;
using Xunit;

namespace TodoApp.API.Tests;

public class TodosApiFunctionalTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string DefaultUserId = "00000000-0000-0000-0000-000000000001";
    private const string SecondUserId = "00000000-0000-0000-0000-000000000002";
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public TodosApiFunctionalTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-User-Id", DefaultUserId);
    }

    [Fact]
    public async Task GetTodos_ReturnsSeededTodos()
    {
        // Act
        var response = await _client.GetAsync("/api/todos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<TodoDto>>();
        result.Should().NotBeNull();
        result!.Items.Should().HaveCountGreaterThan(0);
        result.Items.Should().Contain(todo => todo.Title == "Finish the Todo app");
    }

    [Fact]
    public async Task CreateTodo_AddsNewTodo()
    {
        // Arrange
        var newTodo = new CreateTodoRequest
        {
            Title = "Test Todo",
            Description = "This is a test todo",
            Priority = "High"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/todos", newTodo);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdTodo = await response.Content.ReadFromJsonAsync<TodoDto>();
        createdTodo.Should().NotBeNull();
        createdTodo!.Title.Should().Be("Test Todo");
        createdTodo.Description.Should().Be("This is a test todo");
        createdTodo.Priority.Should().Be("High");
        createdTodo.IsComplete.Should().BeFalse();
    }

    [Fact]
    public async Task GetTodoById_ReturnsCorrectTodo()
    {
        // First, create a todo to get its ID
        var newTodo = new CreateTodoRequest
        {
            Title = "Todo for GetById",
            Description = "Description",
            Priority = "Medium"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/todos", newTodo);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoDto>();

        // Act
        var response = await _client.GetAsync($"/api/todos/{createdTodo!.TodoId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var todo = await response.Content.ReadFromJsonAsync<TodoDto>();
        todo.Should().NotBeNull();
        todo!.TodoId.Should().Be(createdTodo.TodoId);
        todo.Title.Should().Be("Todo for GetById");
    }

    [Fact]
    public async Task UpdateTodo_UpdatesExistingTodo()
    {
        // First, create a todo
        var newTodo = new CreateTodoRequest
        {
            Title = "Original Title",
            Description = "Original Description",
            Priority = "Low"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/todos", newTodo);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoDto>();

        // Arrange update
        var updateRequest = new UpdateTodoRequest
        {
            Title = "Updated Title",
            Description = "Updated Description",
            IsComplete = true,
            Priority = "High"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/todos/{createdTodo!.TodoId}", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedTodo = await response.Content.ReadFromJsonAsync<TodoDto>();
        updatedTodo.Should().NotBeNull();
        updatedTodo!.Title.Should().Be("Updated Title");
        updatedTodo.IsComplete.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteTodo_RemovesTodo()
    {
        // First, create a todo
        var newTodo = new CreateTodoRequest
        {
            Title = "Todo to Delete",
            Description = "Will be deleted"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/todos", newTodo);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoDto>();

        // Act
        var deleteResponse = await _client.DeleteAsync($"/api/todos/{createdTodo!.TodoId}");

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify it's gone
        var getResponse = await _client.GetAsync($"/api/todos/{createdTodo.TodoId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTodos_WithFiltering_ReturnsFilteredResults()
    {
        // Act - filter by incomplete
        var response = await _client.GetAsync("/api/todos?isComplete=false");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<TodoDto>>();
        result.Should().NotBeNull();
        result!.Items.Should().AllSatisfy(todo => todo.IsComplete.Should().BeFalse());
    }

    [Fact]
    public async Task GetTodos_WithPagination_ReturnsPagedResults()
    {
        // Act
        var response = await _client.GetAsync("/api/todos?pageNumber=1&pageSize=2");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<TodoDto>>();
        result.Should().NotBeNull();
        result!.Items.Should().HaveCountLessThanOrEqualTo(2);
        result.PageNumber.Should().Be(1);
    }

    // === Error Case Tests ===

    [Fact]
    public async Task CreateTodo_WithMissingTitle_Returns400BadRequest()
    {
        // Arrange
        var invalidTodo = new CreateTodoRequest
        {
            Title = "", // Empty title - invalid
            Description = "Missing title",
            Priority = "High"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/todos", invalidTodo);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateTodo_WithInvalidPriority_Returns400BadRequest()
    {
        // Arrange
        var invalidTodo = new CreateTodoRequest
        {
            Title = "Valid Title",
            Description = "Valid Description",
            Priority = "InvalidPriority" // Invalid priority
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/todos", invalidTodo);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetTodoById_WithNonExistentId_Returns404NotFound()
    {
        // Act
        var nonExistentId = Guid.NewGuid();
        var response = await _client.GetAsync($"/api/todos/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTodoById_WithInvalidGuid_Returns404NotFound()
    {
        // Act - invalid GUID format is treated as not found
        var response = await _client.GetAsync("/api/todos/invalid-guid");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateTodo_WithNonExistentId_Returns404NotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var updateRequest = new UpdateTodoRequest
        {
            Title = "Updated Title",
            Description = "Updated Description",
            IsComplete = false,
            Priority = "High"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/todos/{nonExistentId}", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateTodo_WithEmptyTitle_Returns400BadRequest()
    {
        // First, create a todo
        var newTodo = new CreateTodoRequest
        {
            Title = "Original Title",
            Description = "Original Description",
            Priority = "Low"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/todos", newTodo);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoDto>();

        // Arrange invalid update
        var invalidUpdateRequest = new UpdateTodoRequest
        {
            Title = "", // Empty title - invalid
            Description = "Updated Description",
            IsComplete = false,
            Priority = "High"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/todos/{createdTodo!.TodoId}", invalidUpdateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteTodo_WithNonExistentId_Returns404NotFound()
    {
        // Act
        var nonExistentId = Guid.NewGuid();
        var response = await _client.DeleteAsync($"/api/todos/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTodos_WithNegativePageNumber_UsesFallback()
    {
        // Act - negative page number should be ignored and defaulted to 1
        var response = await _client.GetAsync("/api/todos?pageNumber=-1&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<TodoDto>>();
        result.Should().NotBeNull();
        result!.PageNumber.Should().Be(1); // Should default to page 1
    }

    [Fact]
    public async Task GetTodos_WithPageSizeAboveMax_CapsAtMax()
    {
        // Act - page size above 100 should be capped at 100
        var response = await _client.GetAsync("/api/todos?pageNumber=1&pageSize=200");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<TodoDto>>();
        result.Should().NotBeNull();
        result!.PageSize.Should().BeLessThanOrEqualTo(100); // Should cap at 100
    }

    [Fact]
    public async Task GetTodos_WithInvalidPageSize_UsesFallback()
    {
        // Act - invalid page size should default to 10
        var response = await _client.GetAsync("/api/todos?pageNumber=1&pageSize=0");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<TodoDto>>();
        result.Should().NotBeNull();
        result!.PageSize.Should().BeGreaterThan(0); // Should default to valid size
    }

    [Fact]
    public async Task GetTodos_FilterByCompletedStatus_ReturnsBothStatuses()
    {
        // Create a completed todo
        var completedTodo = new CreateTodoRequest
        {
            Title = "Completed Todo",
            Description = "This will be completed",
            Priority = "High"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/todos", completedTodo);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoDto>();

        // Mark it as complete
        var updateRequest = new UpdateTodoRequest
        {
            Title = createdTodo!.Title,
            Description = createdTodo.Description,
            IsComplete = true,
            Priority = createdTodo.Priority
        };
        await _client.PutAsJsonAsync($"/api/todos/{createdTodo.TodoId}", updateRequest);

        // Act - get completed todos
        var response = await _client.GetAsync("/api/todos?isComplete=true");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<TodoDto>>();
        result.Should().NotBeNull();
        result!.Items.Should().AllSatisfy(todo => todo.IsComplete.Should().BeTrue());
    }

    [Fact]
    public async Task CreateTodo_WithValidData_ReturnsCreatedStatusAndDto()
    {
        // Arrange
        var newTodo = new CreateTodoRequest
        {
            Title = "New Comprehensive Test Todo",
            Description = "A comprehensive test",
            Priority = "Medium"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/todos", newTodo);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull(); // Should have location header
        var createdTodo = await response.Content.ReadFromJsonAsync<TodoDto>();
        createdTodo.Should().NotBeNull();
        createdTodo!.TodoId.Should().NotBeEmpty();
        createdTodo.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task UpdateTodo_OnlyUpdatesSpecifiedFields()
    {
        // Create a todo
        var newTodo = new CreateTodoRequest
        {
            Title = "Original Title",
            Description = "Original Description",
            Priority = "Low"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/todos", newTodo);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoDto>();

        // Update only the title
        var updateRequest = new UpdateTodoRequest
        {
            Title = "New Title Only",
            Description = createdTodo!.Description, // Keep same
            IsComplete = false,
            Priority = createdTodo.Priority // Keep same
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/todos/{createdTodo.TodoId}", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedTodo = await response.Content.ReadFromJsonAsync<TodoDto>();
        updatedTodo.Should().NotBeNull();
        updatedTodo!.Title.Should().Be("New Title Only");
        updatedTodo.Description.Should().Be("Original Description"); // Should remain unchanged
        updatedTodo.UpdatedAt.Should().BeAfter(createdTodo.CreatedAt);
    }

    [Fact]
    public async Task DeleteTodo_ThenGetTodo_ReturnsNotFound()
    {
        // Create and immediately delete a todo
        var newTodo = new CreateTodoRequest
        {
            Title = "Todo to Delete Comprehensive",
            Description = "Delete test",
            Priority = "Low"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/todos", newTodo);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoDto>();

        // Delete it
        var deleteResponse = await _client.DeleteAsync($"/api/todos/{createdTodo!.TodoId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Act - try to get deleted todo
        var getResponse = await _client.GetAsync($"/api/todos/{createdTodo.TodoId}");

        // Assert
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTodos_ReturnsPaginationMetadata()
    {
        // Act
        var response = await _client.GetAsync("/api/todos?pageNumber=1&pageSize=5");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<TodoDto>>();
        result.Should().NotBeNull();
        result!.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(5);
        result.TotalCount.Should().BeGreaterThan(0);
        result.Items.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task UpdateTodo_WithClearDueDate_ResetsDueDateToNull()
    {
        // Arrange - create todo with due date
        var newTodo = new CreateTodoRequest
        {
            Title = "Todo with due date",
            Description = "Will be cleared",
            Priority = "Medium",
            DueDate = DateTime.UtcNow.AddDays(5)
        };
        var createResponse = await _client.PostAsJsonAsync("/api/todos", newTodo);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoDto>();
        createdTodo.Should().NotBeNull();
        createdTodo!.DueDate.Should().NotBeNull();

        var clearDueDateRequest = new UpdateTodoRequest
        {
            ClearDueDate = true
        };

        // Act
        var updateResponse = await _client.PutAsJsonAsync($"/api/todos/{createdTodo.TodoId}", clearDueDateRequest);

        // Assert
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedTodo = await updateResponse.Content.ReadFromJsonAsync<TodoDto>();
        updatedTodo.Should().NotBeNull();
        updatedTodo!.DueDate.Should().BeNull();
    }

    [Fact]
    public async Task UpdateTodo_WithDueDateAndClearDueDate_Returns400BadRequest()
    {
        // Arrange - create todo
        var newTodo = new CreateTodoRequest
        {
            Title = "Todo for conflict validation",
            Description = "Validation test",
            Priority = "Low"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/todos", newTodo);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoDto>();
        createdTodo.Should().NotBeNull();

        var invalidRequest = new UpdateTodoRequest
        {
            DueDate = DateTime.UtcNow.AddDays(2),
            ClearDueDate = true
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/todos/{createdTodo!.TodoId}", invalidRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetTodos_WithoutUserIdHeader_Returns400BadRequest()
    {
        // Arrange
        using var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/todos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        error.Should().NotBeNull();
        error!.Code.Should().Be("INVALID_USER_ID");
    }

    [Fact]
    public async Task GetTodos_WithInvalidUserIdHeader_Returns400BadRequest()
    {
        // Arrange
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-User-Id", "not-a-guid");

        // Act
        var response = await client.GetAsync("/api/todos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        error.Should().NotBeNull();
        error!.Code.Should().Be("INVALID_USER_ID");
    }

    [Fact]
    public async Task GetTodoById_FromDifferentUser_Returns404NotFound()
    {
        // Arrange - create todo as default user
        var createResponse = await _client.PostAsJsonAsync("/api/todos", new CreateTodoRequest
        {
            Title = "Private todo",
            Description = "Should not leak across users",
            Priority = "Medium"
        });
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoDto>();
        createdTodo.Should().NotBeNull();

        using var otherUserClient = _factory.CreateClient();
        otherUserClient.DefaultRequestHeaders.Add("X-User-Id", SecondUserId);

        // Act
        var response = await otherUserClient.GetAsync($"/api/todos/{createdTodo!.TodoId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
