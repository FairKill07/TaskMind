using MediatR;
using TaskMind.Application.Common;

namespace TaskMind.Application.Features.Auth.Commands.ForgotPassword;

public record ForgotPasswordCommand(
    string Email
) : IRequest<Result>;
