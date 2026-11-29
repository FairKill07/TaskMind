using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Planner.DTOs;

namespace TaskMind.Application.Features.Planner.Commands.RunAssistant;

public sealed record RunPlannerAssistantCommand(PlanAssistantRequest Request)
    : IRequest<Result<AssistantResponse>>;
