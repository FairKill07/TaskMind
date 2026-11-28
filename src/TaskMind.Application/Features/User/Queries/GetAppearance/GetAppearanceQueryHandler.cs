using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.User.DTOs;

namespace TaskMind.Application.Features.User.Queries.GetAppearance;

public class GetAppearanceQueryHandler : IRequestHandler<GetAppearanceQuery, Result<AppearanceSettingsResponse>>
{
    private readonly IAppearanceSettingsRepository _appearanceRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetAppearanceQueryHandler(
        IAppearanceSettingsRepository appearanceRepository,
        ICurrentUserService currentUserService)
    {
        _appearanceRepository = appearanceRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<AppearanceSettingsResponse>> Handle(
        GetAppearanceQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<AppearanceSettingsResponse>(Error.Unauthorized());
        }

        var settings = await _appearanceRepository.GetByUserIdAsync(userId, cancellationToken);
        
        // If no settings exist, return defaults
        if (settings == null)
        {
            return Result.Success(new AppearanceSettingsResponse(
                Theme: "system",
                AccentColor: "Blue"
            ));
        }

        return Result.Success(new AppearanceSettingsResponse(
            Theme: settings.Theme.ToString().ToLower(),
            AccentColor: settings.AccentColor.Value
        ));
    }
}