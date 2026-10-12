using MediatR;
using TaskMind.Application.Common;

namespace TaskMind.Application.Features.Auth.Commands.VerifyEmail;

public record VerifyEmailCommand(
    string Token
) : IRequest<Result>;
