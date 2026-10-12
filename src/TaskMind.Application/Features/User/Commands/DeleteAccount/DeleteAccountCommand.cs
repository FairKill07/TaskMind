using MediatR;
using TaskMind.Application.Common;

namespace TaskMind.Application.Features.User.Commands.DeleteAccount;

public record DeleteAccountCommand(
    string Password
) : IRequest<Result>;