using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;

namespace TaskMind.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public LogoutCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async System.Threading.Tasks.Task<Result> Handle(
        LogoutCommand request,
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
            // Token not found, but we still return success (idempotent)
            return Result.Success();
        }

        // Revoke token
        if (refreshToken.IsValid())
        {
            refreshToken.Revoke();
            _refreshTokenRepository.Update(refreshToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}
