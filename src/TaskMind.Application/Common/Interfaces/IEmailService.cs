namespace TaskMind.Application.Common.Interfaces;

public interface IEmailService
{
    System.Threading.Tasks.Task SendEmailVerificationAsync(string email, string token, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken = default);
}
