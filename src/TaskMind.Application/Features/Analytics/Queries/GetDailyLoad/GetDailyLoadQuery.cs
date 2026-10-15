using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Analytics.DTOs;

namespace TaskMind.Application.Features.Analytics.Queries.GetDailyLoad;

public record GetDailyLoadQuery(
    string Period,
    DateTime? Now
) : IRequest<Result<DailyLoadResponse>>;
