using FluentValidation;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Commands.UpdateTask;

public class UpdateTaskValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskValidator()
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

        RuleFor(x => x.Tags)
            .Must(tags => tags.All(t => !string.IsNullOrWhiteSpace(t)))
            .WithMessage("Tag names cannot be empty")
            .When(x => x.Tags != null && x.Tags.Any());
    }
}
