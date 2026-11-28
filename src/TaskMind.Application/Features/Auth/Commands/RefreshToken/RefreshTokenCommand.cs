using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Auth.DTOs;

namespace TaskMind.Application.Features.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(
    string RefreshToken
) : IRequest<Result<RefreshTokenResponse>>;
