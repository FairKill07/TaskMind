using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Analytics.DTOs;

namespace TaskMind.Application.Features.Analytics.Queries.GetOverview;

public sealed record GetAnalyticsOverviewQuery(
    string? TimeZone,
    DateTime? Now
) : IRequest<Result<AnalyticsOverviewResponse>>;
