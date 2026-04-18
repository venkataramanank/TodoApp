using FluentValidation;
using TodoApp.API.DTOs;

namespace TodoApp.API.Validators;

/// <summary>
/// Validator for UpdateTodoRequest.
/// </summary>
public class UpdateTodoRequestValidator : AbstractValidator<UpdateTodoRequest>
{
    public UpdateTodoRequestValidator()
    {
        RuleFor(x => x.Title)
            .Length(1, 200).WithMessage("Title must be between 1 and 200 characters.")
            .When(x => x.Title != null);

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.")
            .When(x => x.Description != null);

        RuleFor(x => x.Priority)
            .Must(p => new[] { "Low", "Medium", "High" }.Contains(p))
            .WithMessage("Priority must be one of: Low, Medium, High.")
            .When(x => x.Priority != null);

        RuleFor(x => x.DueDate)
            .Must(d => d > DateTime.UtcNow)
            .WithMessage("Due date must be in the future.")
            .When(x => x.DueDate.HasValue);

        RuleFor(x => x)
            .Must(x => !(x.ClearDueDate == true && x.DueDate.HasValue))
            .WithMessage("Provide either dueDate or clearDueDate=true, not both.");
    }
}
