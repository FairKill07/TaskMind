using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Analytics.DTOs;

namespace TaskMind.Application.Features.Analytics.Queries.GetSummary;

public record GetAnalyticsSummaryQuery(
    string Period,
    DateTime? Now
) : IRequest<Result<AnalyticsSummaryResponse>>;
