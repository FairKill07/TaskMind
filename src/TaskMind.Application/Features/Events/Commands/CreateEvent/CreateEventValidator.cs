using FluentValidation;
using TaskMind.Application.Features.Events.DTOs;

namespace TaskMind.Application.Features.Events.Commands.CreateEvent;

public class CreateEventValidator : AbstractValidator<CreateEventRequest>
{
    public CreateEventValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Color)
            .NotEmpty().WithMessage("Color is required")
            .Matches("^#[0-9A-Fa-f]{6}$").WithMessage("Color must be a valid hex color (e.g., #3B82F6)");

        When(x => !x.IsAllDay, () =>
        {
            RuleFor(x => x.StartTime)
                .NotNull().WithMessage("Start time is required for non-all-day events");

            RuleFor(x => x.EndTime)
                .NotNull().WithMessage("End time is required for non-all-day events");

            RuleFor(x => x)
                .Must(x => x.EndTime > x.StartTime)
                .WithMessage("End time must be greater than start time")
                .When(x => x.StartTime.HasValue && x.EndTime.HasValue);
        });
    }
}
