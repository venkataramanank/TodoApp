namespace TodoApp.API.DTOs;

/// <summary>
/// Standard error response.
/// </summary>
public class ErrorResponse
{
    public string Message { get; set; } = string.Empty;
    public string? Code { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
    public int? StatusCode { get; set; }
}
