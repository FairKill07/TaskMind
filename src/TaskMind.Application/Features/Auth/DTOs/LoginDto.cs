namespace TaskMind.Application.Features.Auth.DTOs;

public record LoginRequest(
    string Email,
    string Password,
    bool RememberMe
);

public record LoginResponse(
    string AccessToken,
    string RefreshToken,
    Guid UserId,
    string Email,
    string FullName
);
