using FluentValidation;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Commands.AddSubtask;

public class AddSubtaskValidator : AbstractValidator<CreateSubtaskRequest>
{
    public AddSubtaskValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Subtask title is required")
            .MaximumLength(200).WithMessage("Subtask title must not exceed 200 characters");
    }
}
