using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.User.DTOs;

namespace TaskMind.Application.Features.User.Commands.UpdateProfile;

public record UpdateProfileCommand(
    string FullName,
    string WorkingHoursStart,
    string WorkingHoursEnd
) : IRequest<Result<ProfileResponse>>;