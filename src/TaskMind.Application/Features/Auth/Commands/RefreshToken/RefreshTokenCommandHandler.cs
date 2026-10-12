using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Auth.DTOs;
using TaskMind.Domain.Entities;

namespace TaskMind.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenSettings _tokenSettings;

    public RefreshTokenCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        IUnitOfWork unitOfWork,
        ITokenSettings tokenSettings)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
        _tokenSettings = tokenSettings;
    }

    public async System.Threading.Tasks.Task<Result<RefreshTokenResponse>> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        // Hash the provided token to find it in database
        var tokenHash = _passwordHasher.HashPassword(request.RefreshToken);

        // Find all tokens and validate manually (because we can't hash in query)
        var allUserTokens = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);
        
        if (allUserTokens == null)
        {
            return Result.Failure<RefreshTokenResponse>(
                Error.Unauthorized("Invalid refresh token"));
        }

        // Validate token
        if (!allUserTokens.IsValid())
        {
            return Result.Failure<RefreshTokenResponse>(
                Error.Unauthorized("Refresh token expired or revoked"));
        }

        // Get user
        var user = await _userRepository.GetByIdAsync(allUserTokens.UserId, cancellationToken);
        if (user == null)
        {
            return Result.Failure<RefreshTokenResponse>(
                Error.Unauthorized("User not found"));
        }

        // Revoke old token
        allUserTokens.Revoke();
        _refreshTokenRepository.Update(allUserTokens);

        // Generate new tokens
        var newAccessToken = _jwtService.GenerateAccessToken(user.Id, user.Email);
        var newRefreshTokenString = _jwtService.GenerateRefreshToken();
        var newRefreshTokenHash = _passwordHasher.HashPassword(newRefreshTokenString);

        // Calculate expiration based on RememberMe
        var expirationDays = allUserTokens.RememberMe
            ? _tokenSettings.RefreshTokenRememberMeExpirationDays
            : _tokenSettings.RefreshTokenExpirationDays;

        var newRefreshToken = new Domain.Entities.RefreshToken(
            userId: user.Id,
            tokenHash: newRefreshTokenHash,
            expiresAt: DateTime.UtcNow.AddDays(expirationDays),
            rememberMe: allUserTokens.RememberMe
        );

        await _refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new RefreshTokenResponse(
            AccessToken: newAccessToken,
            RefreshToken: newRefreshTokenString
        ));
    }
}
