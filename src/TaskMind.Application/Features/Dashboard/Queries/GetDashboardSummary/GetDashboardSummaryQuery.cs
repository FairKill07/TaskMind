using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Dashboard.DTOs;

namespace TaskMind.Application.Features.Dashboard.Queries.GetDashboardSummary;

public record GetDashboardSummaryQuery : IRequest<Result<DashboardSummaryResponse>>;
