using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.User.DTOs;
using TaskMind.Domain.Entities;
using TaskMind.Domain.Enums;
using TaskMind.Domain.ValueObjects;

namespace TaskMind.Application.Features.User.Commands.UpdateAppearance;

public class UpdateAppearanceCommandHandler : IRequestHandler<UpdateAppearanceCommand, Result<AppearanceSettingsResponse>>
{
    private readonly IAppearanceSettingsRepository _appearanceRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAppearanceCommandHandler(
        IAppearanceSettingsRepository appearanceRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _appearanceRepository = appearanceRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AppearanceSettingsResponse>> Handle(
        UpdateAppearanceCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<AppearanceSettingsResponse>(Error.Unauthorized());
        }

        // Parse theme
        if (!Enum.TryParse<Theme>(request.Theme, ignoreCase: true, out var theme))
        {
            return Result.Failure<AppearanceSettingsResponse>(
                Error.Validation($"Invalid theme. Allowed values: light, dark, system"));
        }

        // Parse accent color
        Color accentColor;
        try
        {
            accentColor = Color.Create(request.AccentColor);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<AppearanceSettingsResponse>(Error.Validation(ex.Message));
        }

        // Get or create settings
        var settings = await _appearanceRepository.GetByUserIdAsync(userId, cancellationToken);
        
        if (settings == null)
        {
            // Create new settings
            settings = new AppearanceSettings(userId, theme, accentColor);
            await _appearanceRepository.AddAsync(settings, cancellationToken);
        }
        else
        {
            // Update existing settings
            settings.UpdateTheme(theme);
            settings.UpdateAccentColor(accentColor);
            _appearanceRepository.Update(settings);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new AppearanceSettingsResponse(
            Theme: theme.ToString().ToLower(),
            AccentColor: accentColor.Value
        ));
    }
}