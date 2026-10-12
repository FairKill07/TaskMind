using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Auth.DTOs;

namespace TaskMind.Application.Features.Auth.Commands.Login;

public record LoginCommand(
    string Email,
    string Password,
    bool RememberMe
) : IRequest<Result<LoginResponse>>;
