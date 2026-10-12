using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;

namespace TaskMind.Application.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, Result>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _passwordResetTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;

    public ForgotPasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordResetTokenRepository passwordResetTokenRepository,
        IPasswordHasher passwordHasher,
        IEmailService emailService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordResetTokenRepository = passwordResetTokenRepository;
        _passwordHasher = passwordHasher;
        _emailService = emailService;
        _unitOfWork = unitOfWork;
    }

    public async System.Threading.Tasks.Task<Result> Handle(
        ForgotPasswordCommand request,
        CancellationToken cancellationToken)
    {
        // Always return success to prevent email enumeration
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user == null)
        {
            return Result.Success();
        }

        // Generate reset token
        var token = Guid.NewGuid().ToString();
        var tokenHash = _passwordHasher.HashPassword(token);
        
        var resetToken = new Domain.Entities.PasswordResetToken(
            userId: user.Id,
            tokenHash: tokenHash,
            validity: TimeSpan.FromHours(1)
        );

        await _passwordResetTokenRepository.AddAsync(resetToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Send reset email
        await _emailService.SendPasswordResetAsync(request.Email, token, cancellationToken);

        return Result.Success();
    }
}
