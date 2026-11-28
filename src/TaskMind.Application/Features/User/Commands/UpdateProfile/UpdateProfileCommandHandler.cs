using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.User.DTOs;

namespace TaskMind.Application.Features.User.Commands.UpdateProfile;

public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, Result<ProfileResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProfileCommandHandler(
        IUserRepository userRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ProfileResponse>> Handle(
        UpdateProfileCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<ProfileResponse>(Error.Unauthorized());
        }

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return Result.Failure<ProfileResponse>(Error.NotFound("User", userId));
        }

        // Parse time values
        if (!TimeOnly.TryParseExact(request.WorkingHoursStart, "HH:mm", out var startTime))
        {
            return Result.Failure<ProfileResponse>(
                Error.Validation("Invalid working hours start format. Use HH:mm"));
        }

        if (!TimeOnly.TryParseExact(request.WorkingHoursEnd, "HH:mm", out var endTime))
        {
            return Result.Failure<ProfileResponse>(
                Error.Validation("Invalid working hours end format. Use HH:mm"));
        }

        // Update profile
        try
        {
            user.UpdateProfile(request.FullName, startTime, endTime);
            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(new ProfileResponse(
                UserId: user.Id,
                FullName: user.FullName,
                Email: user.Email,
                WorkingHoursStart: user.WorkingHoursStart.ToString("HH:mm"),
                WorkingHoursEnd: user.WorkingHoursEnd.ToString("HH:mm"),
                EmailVerified: user.IsEmailVerified()
            ));
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<ProfileResponse>(Error.Validation(ex.Message));
        }
    }
}