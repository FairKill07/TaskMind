using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Auth.DTOs;
using TaskMind.Domain.Entities;
using TaskMind.Domain.ValueObjects;

namespace TaskMind.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<RegisterResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IEmailVerificationTokenRepository _emailTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCommandHandler(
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

    public async System.Threading.Tasks.Task<Result<RegisterResponse>> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        // Create Email value object with validation
        Email email;
        try
        {
            email = Email.Create(request.Email);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<RegisterResponse>(
                Error.Validation(ex.Message));
        }

        // Check if email already exists
        if (await _userRepository.ExistsByEmailAsync(email.Value, cancellationToken))
        {
            return Result.Failure<RegisterResponse>(
                Error.Conflict("User with this email already exists"));
        }

        // Hash password
        var passwordHash = _passwordHasher.HashPassword(request.Password);

        // Create user
        var user = new Domain.Entities.User(
            fullName: request.FullName,
            email: email,
            passwordHash: passwordHash
        );

        await _userRepository.AddAsync(user, cancellationToken);

        // Create email verification token
        var token = Guid.NewGuid().ToString();
        var tokenHash = _passwordHasher.HashPassword(token);
        var emailToken = new EmailVerificationToken(
            userId: user.Id,
            tokenHash: tokenHash,
            validity: TimeSpan.FromHours(24)
        );

        await _emailTokenRepository.AddAsync(emailToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Send verification email (non-blocking, log errors but don't fail registration)
        try
        {
            await _emailService.SendEmailVerificationAsync(
                email.Value,
                token,
                cancellationToken
            );
        }
        catch (Exception)
        {
            // Log error but don't fail registration
            // User can request resend later
        }

        return Result.Success(new RegisterResponse(
            UserId: user.Id,
            Email: user.Email,
            Message: "Registration successful. Please check your email to verify your account."
        ));
    }
}
