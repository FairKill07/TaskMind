using FluentValidation;
using TaskMind.Application.Features.User.DTOs;

namespace TaskMind.Application.Features.User.Validators;

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required")
            .MaximumLength(200).WithMessage("Full name must not exceed 200 characters");

        RuleFor(x => x.WorkingHoursStart)
            .NotEmpty().WithMessage("Working hours start is required")
            .Must(BeValidTime).WithMessage("Working hours start must be in HH:mm format");

        RuleFor(x => x.WorkingHoursEnd)
            .NotEmpty().WithMessage("Working hours end is required")
            .Must(BeValidTime).WithMessage("Working hours end must be in HH:mm format");

        RuleFor(x => x)
            .Must(x => BeValidTimeRange(x.WorkingHoursStart, x.WorkingHoursEnd))
            .WithMessage("Working hours end must be greater than start");
    }

    private bool BeValidTime(string time)
    {
        return TimeOnly.TryParseExact(time, "HH:mm", out _);
    }

    private bool BeValidTimeRange(string start, string end)
    {
        if (!TimeOnly.TryParseExact(start, "HH:mm", out var startTime) ||
            !TimeOnly.TryParseExact(end, "HH:mm", out var endTime))
            return true; // Let individual validators handle invalid format

        return endTime > startTime;
    }
}

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.OldPassword)
            .NotEmpty().WithMessage("Old password is required");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters");

        RuleFor(x => x.NewPasswordConfirmation)
            .NotEmpty().WithMessage("Password confirmation is required")
            .Equal(x => x.NewPassword).WithMessage("Passwords must match");
    }
}

public class DeleteAccountRequestValidator : AbstractValidator<DeleteAccountRequest>
{
    public DeleteAccountRequestValidator()
    {
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required for account deletion");
    }
}

public class UpdateAppearanceRequestValidator : AbstractValidator<UpdateAppearanceRequest>
{
    private static readonly string[] ValidThemes = { "light", "dark", "system" };

    public UpdateAppearanceRequestValidator()
    {
        RuleFor(x => x.Theme)
            .NotEmpty().WithMessage("Theme is required")
            .Must(t => ValidThemes.Contains(t.ToLower()))
            .WithMessage($"Theme must be one of: {string.Join(", ", ValidThemes)}");

        RuleFor(x => x.AccentColor)
            .NotEmpty().WithMessage("Accent color is required");
    }
}