using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Planner.DTOs;

namespace TaskMind.Application.Features.Planner.Queries.GetDayPlan;

public sealed record GetDayPlanQuery(DateOnly? Date, string? TimeZone) : IRequest<Result<DayPlanDto>>;
