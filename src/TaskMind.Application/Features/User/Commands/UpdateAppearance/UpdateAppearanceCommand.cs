using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.User.DTOs;

namespace TaskMind.Application.Features.User.Commands.UpdateAppearance;

public record UpdateAppearanceCommand(
    string Theme,
    string AccentColor
) : IRequest<Result<AppearanceSettingsResponse>>;