using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Analytics.DTOs;

namespace TaskMind.Application.Features.Analytics.Queries.GetCompletionChart;

public record GetCompletionChartQuery(
    string Period,
    DateTime? Now
) : IRequest<Result<CompletionChartResponse>>;
