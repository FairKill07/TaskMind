using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Analytics.DTOs;

namespace TaskMind.Application.Features.Analytics.Queries.GetByCategory;

public record GetByCategoryQuery(
    string Period,
    DateTime? Now
) : IRequest<Result<ByCategoryResponse>>;
