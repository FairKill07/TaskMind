using MediatR;
using TaskMind.Application.Common;

namespace TaskMind.Application.Features.Auth.Commands.ResendVerification;

public record ResendVerificationCommand(string Email) : IRequest<Result>;
