using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TaskMind.Application.Common.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace TaskMind.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _smtpUsername;
    private readonly string _smtpPassword;
    private readonly bool _useSandbox;

    public EmailService(
        IConfiguration configuration,
        ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        
        _fromEmail = _configuration["Email:FromEmail"] ?? "from@example.com";
        _fromName = _configuration["Email:FromName"] ?? "TaskMind";
        
        // Check if using sandbox mode
        _useSandbox = bool.Parse(_configuration["Email:UseSandbox"] ?? "true");
        
        if (_useSandbox)
        {
            // Mailtrap Sandbox settings for testing
            _smtpHost = _configuration["Email:Sandbox:Host"] ?? "sandbox.smtp.mailtrap.io";
            _smtpPort = int.Parse(_configuration["Email:Sandbox:Port"] ?? "2525");
            _smtpUsername = _configuration["Email:Sandbox:Username"] ?? "";
            _smtpPassword = _configuration["Email:Sandbox:Password"] ?? "";
            
            _logger.LogInformation("EmailService initialized in SANDBOX mode. Host: {Host}:{Port}", _smtpHost, _smtpPort);
        }
        else
        {
            // Mailtrap Production (live) settings
            _smtpHost = _configuration["Email:Production:Host"] ?? "live.smtp.mailtrap.io";
            _smtpPort = int.Parse(_configuration["Email:Production:Port"] ?? "587");
            _smtpUsername = _configuration["Email:Production:Username"] ?? "api";
            _smtpPassword = Environment.GetEnvironmentVariable("MAILTRAP_API_TOKEN")
                           ?? _configuration["Email:Production:ApiToken"] ?? "";
            
            _logger.LogInformation("EmailService initialized in PRODUCTION mode. Host: {Host}:{Port}, From: {FromEmail}", 
                _smtpHost, _smtpPort, _fromEmail);
        }

        if (string.IsNullOrEmpty(_smtpPassword))
        {
            _logger.LogWarning("SMTP credentials not configured. Email sending will fail.");
        }
    }

    public async Task SendEmailVerificationAsync(string email, string token, CancellationToken cancellationToken = default)
    {
        var subject = "Verify your email address";
        var verificationUrl = FrontendLink("verify-email", token);
        
        var htmlBody = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <title>Verify your email</title>
</head>
<body style=""font-family: Arial, sans-serif; line-height: 1.6; color: #333;"">
    <div style=""max-width: 600px; margin: 0 auto; padding: 20px;"">
        <h2 style=""color: #4F46E5;"">Welcome to TaskMind!</h2>
        <p>Please verify your email address by clicking the button below:</p>
        <p style=""margin: 30px 0;"">
            <a href=""{verificationUrl}"" 
               style=""background-color: #4F46E5; color: white; padding: 12px 24px; 
                      text-decoration: none; border-radius: 5px; display: inline-block;"">
                Verify Email Address
            </a>
        </p>
        <p style=""color: #666; font-size: 14px;"">
            Or copy this link to your browser:<br>
            <a href=""{verificationUrl}"">{verificationUrl}</a>
        </p>
        <p style=""color: #666; font-size: 14px;"">
            This link will expire in 24 hours.
        </p>
        <p style=""color: #999; font-size: 12px; margin-top: 40px;"">
            If you didn't create an account, please ignore this email.
        </p>
    </div>
</body>
</html>";

        var textBody = $@"Welcome to TaskMind!

Please verify your email address by visiting:
{verificationUrl}

This link will expire in 24 hours.

If you didn't create an account, please ignore this email.";

        await SendEmailAsync(email, subject, htmlBody, textBody, cancellationToken);
    }

    public async Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken = default)
    {
        var subject = "Reset your password";
        var resetUrl = FrontendLink("reset-password", token);
        
        var htmlBody = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <title>Reset your password</title>
</head>
<body style=""font-family: Arial, sans-serif; line-height: 1.6; color: #333;"">
    <div style=""max-width: 600px; margin: 0 auto; padding: 20px;"">
        <h2 style=""color: #4F46E5;"">Password Reset Request</h2>
        <p>You requested to reset your password. Click the button below to proceed:</p>
        <p style=""margin: 30px 0;"">
            <a href=""{resetUrl}"" 
               style=""background-color: #4F46E5; color: white; padding: 12px 24px; 
                      text-decoration: none; border-radius: 5px; display: inline-block;"">
                Reset Password
            </a>
        </p>
        <p style=""color: #666; font-size: 14px;"">
            Or copy this link to your browser:<br>
            <a href=""{resetUrl}"">{resetUrl}</a>
        </p>
        <p style=""color: #666; font-size: 14px;"">
            This link will expire in 1 hour.
        </p>
        <p style=""color: #999; font-size: 12px; margin-top: 40px;"">
            If you didn't request a password reset, please ignore this email.
        </p>
    </div>
</body>
</html>";

        var textBody = $@"Password Reset Request

You requested to reset your password. Visit this link:
{resetUrl}

This link will expire in 1 hour.

If you didn't request a password reset, please ignore this email.";

        await SendEmailAsync(email, subject, htmlBody, textBody, cancellationToken);
    }

    private string FrontendLink(string page, string token) =>
        $"{(_configuration["App:FrontendUrl"] ?? "http://localhost:3000").TrimEnd('/')}/auth/{page}?token={Uri.EscapeDataString(token)}";

    private async Task SendEmailAsync(
        string toEmail, 
        string subject, 
        string htmlBody, 
        string textBody, 
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(_smtpPassword))
        {
            _logger.LogError("Cannot send email: SMTP credentials not configured");
            throw new InvalidOperationException("SMTP credentials not configured");
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_fromName, _fromEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                TextBody = textBody,
                HtmlBody = htmlBody
            };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            
            _logger.LogInformation("Connecting to SMTP at {Host}:{Port} (Mode: {Mode})", 
                _smtpHost, _smtpPort, _useSandbox ? "SANDBOX" : "PRODUCTION");
            
            await client.ConnectAsync(_smtpHost, _smtpPort, SecureSocketOptions.StartTls, cancellationToken);
            
            await client.AuthenticateAsync(_smtpUsername, _smtpPassword, cancellationToken);
            
            _logger.LogInformation("Sending email to {Email}, Subject: {Subject}", toEmail, subject);
            
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            if (_useSandbox)
            {
                _logger.LogInformation("✓ Email sent successfully to {Email}. Check inbox at: https://mailtrap.io/inboxes", toEmail);
            }
            else
            {
                _logger.LogInformation("✓ Email sent successfully to {Email}. Check logs at: https://mailtrap.io/sending/email_logs", toEmail);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "✗ Exception while sending email to {Email}", toEmail);
            throw;
        }
    }
}
