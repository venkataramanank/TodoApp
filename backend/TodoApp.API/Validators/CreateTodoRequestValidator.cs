using FluentValidation;
using TodoApp.API.DTOs;

namespace TodoApp.API.Validators;

/// <summary>
/// Validator for CreateTodoRequest.
/// </summary>
public class CreateTodoRequestValidator : AbstractValidator<CreateTodoRequest>
{
    public CreateTodoRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .Length(1, 200).WithMessage("Title must be between 1 and 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.");

        RuleFor(x => x.Priority)
            .Must(p => p == null || new[] { "Low", "Medium", "High" }.Contains(p))
            .WithMessage("Priority must be one of: Low, Medium, High.");

        RuleFor(x => x.DueDate)
            .Must(d => d == null || d > DateTime.UtcNow)
            .WithMessage("Due date must be in the future.");
    }
}
