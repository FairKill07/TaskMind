namespace TaskMind.Application.Features.User.DTOs;

public record ProfileResponse(
    Guid UserId,
    string FullName,
    string Email,
    string WorkingHoursStart,
    string WorkingHoursEnd,
    bool EmailVerified
);

public record UpdateProfileRequest(
    string FullName,
    string WorkingHoursStart,
    string WorkingHoursEnd
);

public record ChangePasswordRequest(
    string OldPassword,
    string NewPassword,
    string NewPasswordConfirmation
);

public record DeleteAccountRequest(
    string Password
);

public record AppearanceSettingsResponse(
    string Theme,
    string AccentColor
);

public record UpdateAppearanceRequest(
    string Theme,
    string AccentColor
);