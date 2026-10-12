using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Domain.Entities;

namespace TaskMind.Application.Features.Auth.Commands.ResendVerification;

public class ResendVerificationCommandHandler : IRequestHandler<ResendVerificationCommand, Result>
{
    private readonly IUserRepository _userRepository;
    private readonly IEmailVerificationTokenRepository _emailTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;

    public ResendVerificationCommandHandler(
        IUserRepository userRepository,
        IEmailVerificationTokenRepository emailTokenRepository,
        IPasswordHasher passwordHasher,
        IEmailService emailService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _emailTokenRepository = emailTokenRepository;
        _passwordHasher = passwordHasher;
        _emailService = emailService;
        _unitOfWork = unitOfWork;
    }

    public async System.Threading.Tasks.Task<Result> Handle(
        ResendVerificationCommand request,
        CancellationToken cancellationToken)
    {
        // Always return success to prevent email enumeration
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user == null)
        {
            return Result.Success();
        }

        // Check if email is already verified
        if (user.IsEmailVerified())
        {
            return Result.Success();
        }

        // Invalidate old tokens by deleting them
        await _emailTokenRepository.DeleteExpiredTokensAsync(cancellationToken);

        // Create new verification token
        var token = Guid.NewGuid().ToString();
        var tokenHash = _passwordHasher.HashPassword(token);
        var emailToken = new EmailVerificationToken(
            userId: user.Id,
            tokenHash: tokenHash,
            validity: TimeSpan.FromHours(24)
        );

        await _emailTokenRepository.AddAsync(emailToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Send verification email (non-blocking, log errors but don't fail)
        try
        {
            await _emailService.SendEmailVerificationAsync(
                user.Email,
                token,
                cancellationToken
            );
        }
        catch (Exception)
        {
            // Log error but don't fail request
            // User can retry later
        }

        return Result.Success();
    }
}
