using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Domain.Entities;

namespace TaskMind.Application.Features.Auth.Commands.VerifyEmail;

public class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, Result>
{
    private readonly IUserRepository _userRepository;
    private readonly IEmailVerificationTokenRepository _emailTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public VerifyEmailCommandHandler(
        IUserRepository userRepository,
        IEmailVerificationTokenRepository emailTokenRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _emailTokenRepository = emailTokenRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async System.Threading.Tasks.Task<Result> Handle(
        VerifyEmailCommand request,
        CancellationToken cancellationToken)
    {
        // Get all valid tokens
        var validTokens = await _emailTokenRepository.GetAllValidTokensAsync(cancellationToken);

        // Find matching token by verifying hash
        EmailVerificationToken? emailToken = null;
        foreach (var token in validTokens)
        {
            if (_passwordHasher.VerifyPassword(request.Token, token.TokenHash))
            {
                emailToken = token;
                break;
            }
        }

        if (emailToken == null || !emailToken.IsValid())
        {
            return Result.Failure(Error.Validation("Invalid or expired verification token"));
        }

        // Get user
        var user = await _userRepository.GetByIdAsync(emailToken.UserId, cancellationToken);
        if (user == null)
        {
            return Result.Failure(Error.NotFound("User", emailToken.UserId));
        }

        // Verify email
        user.VerifyEmail();
        _userRepository.Update(user);

        // Mark token as used
        emailToken.MarkAsUsed();
        _emailTokenRepository.Update(emailToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
