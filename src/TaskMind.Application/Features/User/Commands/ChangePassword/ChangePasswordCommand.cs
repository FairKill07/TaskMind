using MediatR;
using TaskMind.Application.Common;

namespace TaskMind.Application.Features.User.Commands.ChangePassword;

public record ChangePasswordCommand(
    string OldPassword,
    string NewPassword,
    string NewPasswordConfirmation
) : IRequest<Result>;