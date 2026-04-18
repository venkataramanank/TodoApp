using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using TodoApp.API.DTOs;
using Xunit;

namespace TodoApp.API.Tests;

public class TodosApiFunctionalTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public TodosApiFunctionalTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-User-Id", "00000000-0000-0000-0000-000000000001");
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
}
