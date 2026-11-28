using FluentValidation;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Commands.CreateTask;

public class CreateTaskValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.EstimatedTimeMinutes)
            .GreaterThan(0).WithMessage("Estimated time must be greater than 0")
            .LessThanOrEqualTo(1440).WithMessage("Estimated time must not exceed 24 hours")
            .When(x => x.EstimatedTimeMinutes.HasValue);

        RuleFor(x => x.DueAt)
            .GreaterThan(DateTime.UtcNow.AddMinutes(-5)).WithMessage("Due date cannot be in the past")
            .When(x => x.DueAt.HasValue);

        RuleFor(x => x.Tags)
            .Must(tags => tags.All(t => !string.IsNullOrWhiteSpace(t)))
            .WithMessage("Tag names cannot be empty")
            .When(x => x.Tags != null && x.Tags.Any());
    }
}
