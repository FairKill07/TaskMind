using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.User.DTOs;

namespace TaskMind.Application.Features.User.Queries.GetProfile;

public class GetProfileQueryHandler : IRequestHandler<GetProfileQuery, Result<ProfileResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetProfileQueryHandler(
        IUserRepository userRepository,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ProfileResponse>> Handle(
        GetProfileQuery request,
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

        return Result.Success(new ProfileResponse(
            UserId: user.Id,
            FullName: user.FullName,
            Email: user.Email,
            WorkingHoursStart: user.WorkingHoursStart.ToString("HH:mm"),
            WorkingHoursEnd: user.WorkingHoursEnd.ToString("HH:mm"),
            EmailVerified: user.IsEmailVerified()
        ));
    }
}