namespace TaskMind.Application.Features.Auth.DTOs;

public record RegisterRequest(
    string FullName,
    string Email,
    string Password,
    string PasswordConfirmation,
    bool TermsAccepted
);

public record RegisterResponse(
    Guid UserId,
    string Email,
    string Message
);
