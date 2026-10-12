using MediatR;
using TaskMind.Application.Common;

namespace TaskMind.Application.Features.Auth.Commands.ResetPassword;

public record ResetPasswordCommand(
    string Token,
    string NewPassword,
    string NewPasswordConfirmation
) : IRequest<Result>;
