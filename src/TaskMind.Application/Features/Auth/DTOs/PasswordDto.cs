namespace TaskMind.Application.Features.Auth.DTOs;

public record VerifyEmailRequest(
    string Token
);

public record ResendVerificationRequest(
    string Email
);

public record ForgotPasswordRequest(
    string Email
);

public record ResetPasswordRequest(
    string Token,
    string NewPassword,
    string NewPasswordConfirmation
);
