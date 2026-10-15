using FluentValidation;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Commands.UpdateSubtask;

public class UpdateSubtaskValidator : AbstractValidator<UpdateSubtaskRequest>
{
    public UpdateSubtaskValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Subtask title is required")
            .MaximumLength(200).WithMessage("Subtask title must not exceed 200 characters");

        RuleFor(x => x.Position)
            .GreaterThanOrEqualTo(0).WithMessage("Position must be greater than or equal to 0");
    }
}
