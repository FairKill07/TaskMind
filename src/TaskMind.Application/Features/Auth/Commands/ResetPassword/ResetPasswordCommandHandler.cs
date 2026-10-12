using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Domain.Entities;

namespace TaskMind.Application.Features.Auth.Commands.ResetPassword;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, Result>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _passwordResetTokenRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public ResetPasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordResetTokenRepository passwordResetTokenRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordResetTokenRepository = passwordResetTokenRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async System.Threading.Tasks.Task<Result> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken)
    {
        // Get all valid tokens
        var validTokens = await _passwordResetTokenRepository.GetAllValidTokensAsync(cancellationToken);

        // Find matching token by verifying hash
        PasswordResetToken? resetToken = null;
        foreach (var token in validTokens)
        {
            if (_passwordHasher.VerifyPassword(request.Token, token.TokenHash))
            {
                resetToken = token;
                break;
            }
        }

        if (resetToken == null || !resetToken.IsValid())
        {
            return Result.Failure(Error.Validation("Invalid or expired reset token"));
        }

        // Get user
        var user = await _userRepository.GetByIdAsync(resetToken.UserId, cancellationToken);
        if (user == null)
        {
            return Result.Failure(Error.NotFound("User", resetToken.UserId));
        }

        // Update password
        var newPasswordHash = _passwordHasher.HashPassword(request.NewPassword);
        user.UpdatePassword(newPasswordHash);
        _userRepository.Update(user);

        // Mark token as used
        resetToken.MarkAsUsed();
        _passwordResetTokenRepository.Update(resetToken);

        // Revoke all refresh tokens for security
        var userTokens = await _refreshTokenRepository.GetAllByUserIdAsync(user.Id, cancellationToken);
        foreach (var token in userTokens)
        {
            if (token.IsValid())
            {
                token.Revoke();
                _refreshTokenRepository.Update(token);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
