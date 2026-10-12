using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.User.DTOs;

namespace TaskMind.Application.Features.User.Queries.GetAppearance;

public record GetAppearanceQuery : IRequest<Result<AppearanceSettingsResponse>>;