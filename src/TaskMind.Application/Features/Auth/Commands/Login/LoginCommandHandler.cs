using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Auth.DTOs;
using TaskMind.Domain.Entities;

namespace TaskMind.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenSettings _tokenSettings;

    public LoginCommandHandler(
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

    public async System.Threading.Tasks.Task<Result<LoginResponse>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        // Find user by email
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user == null)
        {
            return Result.Failure<LoginResponse>(
                Error.Unauthorized("Invalid email or password"));
        }

        // Verify password
        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Result.Failure<LoginResponse>(
                Error.Unauthorized("Invalid email or password"));
        }

        // Check if email is verified
        if (!user.IsEmailVerified())
        {
            return Result.Failure<LoginResponse>(
                Error.Forbidden("Please verify your email before logging in"));
        }

        // Generate tokens
        var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Email);
        var refreshTokenString = _jwtService.GenerateRefreshToken();
        var refreshTokenHash = _passwordHasher.HashPassword(refreshTokenString);

        // Calculate expiration based on RememberMe
        var expirationDays = request.RememberMe
            ? _tokenSettings.RefreshTokenRememberMeExpirationDays
            : _tokenSettings.RefreshTokenExpirationDays;

        var refreshToken = new Domain.Entities.RefreshToken(
            userId: user.Id,
            tokenHash: refreshTokenHash,
            expiresAt: DateTime.UtcNow.AddDays(expirationDays),
            rememberMe: request.RememberMe
        );

        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new LoginResponse(
            AccessToken: accessToken,
            RefreshToken: refreshTokenString,
            UserId: user.Id,
            Email: user.Email,
            FullName: user.FullName
        ));
    }
}
