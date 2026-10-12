using MediatR;
using TaskMind.Application.Common;

namespace TaskMind.Application.Features.Auth.Commands.Logout;

public record LogoutCommand(
    string RefreshToken
) : IRequest<Result>;
