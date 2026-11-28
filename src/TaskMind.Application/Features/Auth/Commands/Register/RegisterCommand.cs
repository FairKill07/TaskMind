using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Auth.DTOs;

namespace TaskMind.Application.Features.Auth.Commands.Register;

public record RegisterCommand(
    string FullName,
    string Email,
    string Password,
    string PasswordConfirmation,
    bool TermsAccepted
) : IRequest<Result<RegisterResponse>>;
