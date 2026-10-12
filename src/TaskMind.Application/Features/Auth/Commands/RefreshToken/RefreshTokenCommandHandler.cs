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
        // Get all valid tokens (we can't query by hash because BCrypt generates different hash each time)
        var validTokens = await _refreshTokenRepository.GetAllValidTokensAsync(cancellationToken);

        // Find matching token by verifying hash
        Domain.Entities.RefreshToken? refreshToken = null;
        foreach (var token in validTokens)
        {
            if (_passwordHasher.VerifyPassword(request.RefreshToken, token.TokenHash))
            {
                refreshToken = token;
                break;
            }
        }

        if (refreshToken == null)
        {
            return Result.Failure<RefreshTokenResponse>(
                Error.Unauthorized("Invalid refresh token"));
        }

        // Validate token (double check, should be valid from query)
        if (!refreshToken.IsValid())
        {
            return Result.Failure<RefreshTokenResponse>(
                Error.Unauthorized("Refresh token expired or revoked"));
        }

        // Get user
        var user = await _userRepository.GetByIdAsync(refreshToken.UserId, cancellationToken);
        if (user == null)
        {
            return Result.Failure<RefreshTokenResponse>(
                Error.Unauthorized("User not found"));
        }

        // Revoke old token
        refreshToken.Revoke();
        _refreshTokenRepository.Update(refreshToken);

        // Generate new tokens
        var newAccessToken = _jwtService.GenerateAccessToken(user.Id, user.Email);
        var newRefreshTokenString = _jwtService.GenerateRefreshToken();
        var newRefreshTokenHash = _passwordHasher.HashPassword(newRefreshTokenString);

        // Calculate expiration based on RememberMe
        var expirationDays = refreshToken.RememberMe
            ? _tokenSettings.RefreshTokenRememberMeExpirationDays
            : _tokenSettings.RefreshTokenExpirationDays;

        var newRefreshToken = new Domain.Entities.RefreshToken(
            userId: user.Id,
            tokenHash: newRefreshTokenHash,
            expiresAt: DateTime.UtcNow.AddDays(expirationDays),
            rememberMe: refreshToken.RememberMe
        );

        await _refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new RefreshTokenResponse(
            AccessToken: newAccessToken,
            RefreshToken: newRefreshTokenString
        ));
    }
}
