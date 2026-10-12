using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Tags.DTOs;

namespace TaskMind.Application.Features.Tags.Queries.SearchTags;

public record SearchTagsQuery(
    string? Search
) : IRequest<Result<List<TagResponse>>>;