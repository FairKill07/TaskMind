using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Tags.DTOs;

namespace TaskMind.Application.Features.Tags.Queries.SearchTags;

public class SearchTagsQueryHandler : IRequestHandler<SearchTagsQuery, Result<List<TagResponse>>>
{
    private readonly ITagRepository _tagRepository;
    private readonly ICurrentUserService _currentUserService;

    public SearchTagsQueryHandler(
        ITagRepository tagRepository,
        ICurrentUserService currentUserService)
    {
        _tagRepository = tagRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<TagResponse>>> Handle(
        SearchTagsQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<List<TagResponse>>(Error.Unauthorized());
        }

        var tags = await _tagRepository.SearchByNameAsync(request.Search ?? string.Empty, userId, cancellationToken);

        var response = tags
            .Select(t => new TagResponse(
                Id: t.Id,
                Name: t.Name
            ))
            .ToList();

        return Result.Success(response);
    }
}