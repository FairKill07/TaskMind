using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskMind.Application.Features.Auth.Commands.ForgotPassword;
using TaskMind.Application.Features.Auth.Commands.Login;
using TaskMind.Application.Features.Auth.Commands.Logout;
using TaskMind.Application.Features.Auth.Commands.RefreshToken;
using TaskMind.Application.Features.Auth.Commands.Register;
using TaskMind.Application.Features.Auth.Commands.ResendVerification;
using TaskMind.Application.Features.Auth.Commands.ResetPassword;
using TaskMind.Application.Features.Auth.Commands.VerifyEmail;
using TaskMind.Application.Features.Auth.DTOs;

namespace TaskMind.API.Controllers;

/// <summary>
/// Контроллер для управления аутентификацией и авторизацией пользователей
/// </summary>
[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly string _loginUrl;

    public AuthController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _loginUrl = $"{(configuration["App:FrontendUrl"] ?? "http://localhost:3000").TrimEnd('/')}/auth/login";
    }

    /// <summary>
    /// Регистрация нового пользователя
    /// </summary>
    /// <param name="request">Данные для регистрации</param>
    /// <returns>JWT токен и информация о пользователе</returns>
    /// <response code="200">Регистрация успешна</response>
    /// <response code="400">Ошибка валидации данных</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var command = new RegisterCommand(
            request.FullName,
            request.Email,
            request.Password,
            request.PasswordConfirmation,
            request.TermsAccepted
        );

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Подтверждение email адреса
    /// </summary>
    /// <param name="request">Токен верификации</param>
    /// <returns>Результат подтверждения</returns>
    /// <response code="200">Email успешно подтвержден</response>
    /// <response code="400">Неверный или истекший токен</response>
    [HttpPost("verify-email")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
    {
        var command = new VerifyEmailCommand(request.Token);
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { message = "Email verified successfully" });
    }

    /// <summary>
    /// Подтверждение email адреса через GET (для клика по ссылке в письме)
    /// </summary>
    /// <param name="token">Токен верификации</param>
    /// <returns>HTML страница с результатом</returns>
    /// <response code="200">Email успешно подтвержден</response>
    [HttpGet("verify-email")]
    [AllowAnonymous]
    [Produces("text/html")]
    public async Task<IActionResult> VerifyEmailGet([FromQuery] string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return Content(GenerateHtmlResponse(
                success: false,
                title: "Verification Failed",
                message: "Invalid verification link. Token is missing.",
                description: "Please check your email and try again with the correct link."
            ), "text/html");
        }

        var command = new VerifyEmailCommand(token);
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return Content(GenerateHtmlResponse(
                success: false,
                title: "Verification Failed",
                message: result.Error.Message,
                description: "Your verification link may have expired or is invalid. Please request a new verification email."
            ), "text/html");
        }

        return Content(GenerateHtmlResponse(
            success: true,
            title: "Email Verified!",
            message: "Your email has been successfully verified.",
            description: "You can now log in to your account and start using TaskMind."
        ), "text/html");
    }

    /// <summary>
    /// Повторная отправка письма верификации
    /// </summary>
    /// <param name="request">Email для повторной отправки</param>
    /// <returns>Результат отправки</returns>
    /// <response code="200">Письмо отправлено</response>
    /// <remarks>
    /// Всегда возвращает успех для предотвращения перечисления email адресов
    /// </remarks>
    [HttpPost("resend-verification")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ResendVerification([FromBody] ResendVerificationRequest request)
    {
        var command = new ResendVerificationCommand(request.Email);
        await _mediator.Send(command);

        return Ok(new { message = "If the email exists and is not verified, a verification email has been sent" });
    }

    /// <summary>
    /// Вход в учетную запись
    /// </summary>
    /// <param name="request">Данные для входа (email и пароль)</param>
    /// <returns>JWT токен и refresh токен</returns>
    /// <response code="200">Вход выполнен успешно</response>
    /// <response code="401">Неверный email или пароль</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var command = new LoginCommand(
            request.Email,
            request.Password,
            request.RememberMe
        );

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Обновление access токена с помощью refresh токена
    /// </summary>
    /// <param name="request">Refresh токен</param>
    /// <returns>Новая пара токенов</returns>
    /// <response code="200">Токен успешно обновлен</response>
    /// <response code="401">Неверный или истекший refresh токен</response>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RefreshTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var command = new RefreshTokenCommand(request.RefreshToken);
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Выход из системы (инвалидация refresh токена)
    /// </summary>
    /// <param name="request">Refresh токен для инвалидации</param>
    /// <returns>Результат выхода</returns>
    /// <response code="200">Выход выполнен успешно</response>
    /// <response code="400">Ошибка при выходе</response>
    /// <response code="401">Требуется авторизация</response>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
    {
        var command = new LogoutCommand(request.RefreshToken);
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { message = "Logged out successfully" });
    }

    /// <summary>
    /// Запрос на сброс пароля
    /// </summary>
    /// <param name="request">Email пользователя</param>
    /// <returns>Результат запроса</returns>
    /// <response code="200">Если email существует, письмо для сброса пароля отправлено</response>
    /// <remarks>
    /// Всегда возвращает успех для предотвращения перечисления email адресов
    /// </remarks>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var command = new ForgotPasswordCommand(request.Email);
        var result = await _mediator.Send(command);

        // Always return success to prevent email enumeration
        return Ok(new { message = "If the email exists, a password reset link has been sent" });
    }

    /// <summary>
    /// Сброс пароля с использованием токена
    /// </summary>
    /// <param name="request">Токен и новый пароль</param>
    /// <returns>Результат сброса пароля</returns>
    /// <response code="200">Пароль успешно изменен</response>
    /// <response code="400">Неверный или истекший токен</response>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var command = new ResetPasswordCommand(
            request.Token,
            request.NewPassword,
            request.NewPasswordConfirmation
        );

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { message = "Password reset successfully" });
    }

    /// <summary>
    /// Страница сброса пароля (для клика по ссылке в письме)
    /// </summary>
    /// <param name="token">Токен сброса пароля</param>
    /// <returns>HTML форма для сброса пароля</returns>
    [HttpGet("reset-password")]
    [AllowAnonymous]
    [Produces("text/html")]
    public IActionResult ResetPasswordPage([FromQuery] string? token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return Content(GenerateResetPasswordForm(null, "Token is missing. Please check your email for the correct link."), "text/html");
        }

        return Content(GenerateResetPasswordForm(token, null), "text/html");
    }

    private string GenerateHtmlResponse(bool success, string title, string message, string description)
    {
        var url = System.Net.WebUtility.HtmlEncode(_loginUrl);
        var redirect = success ? $@"<meta http-equiv=""refresh"" content=""10;url={url}"">" : "";
        var hint = success ? "<p>You’ll be redirected in 10 seconds.</p>" : "";
        var color = success ? "#10B981" : "#EF4444";
        var icon = success ? "✓" : "✗";
        var backgroundColor = success ? "#ECFDF5" : "#FEF2F2";

        return $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>{title}</title>
    <meta name=""referrer"" content=""no-referrer"">
    {redirect}
    <style>
        * {{
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }}
        body {{
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
        }}
        .container {{
            background: white;
            border-radius: 16px;
            box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1), 0 10px 10px -5px rgba(0, 0, 0, 0.04);
            max-width: 500px;
            width: 100%;
            padding: 40px;
            text-align: center;
        }}
        .icon {{
            width: 80px;
            height: 80px;
            border-radius: 50%;
            background-color: {backgroundColor};
            color: {color};
            font-size: 48px;
            font-weight: bold;
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0 auto 24px;
        }}
        h1 {{
            color: #1F2937;
            font-size: 28px;
            margin-bottom: 12px;
            font-weight: 600;
        }}
        .message {{
            color: #4B5563;
            font-size: 18px;
            margin-bottom: 16px;
            font-weight: 500;
        }}
        .description {{
            color: #6B7280;
            font-size: 14px;
            line-height: 1.6;
            margin-bottom: 32px;
        }}
        .footer {{
            border-top: 1px solid #E5E7EB;
            padding-top: 24px;
            color: #9CA3AF;
            font-size: 12px;
        }}
        .brand {{
            color: #4F46E5;
            font-weight: 600;
        }}
        .login {{ display: inline-block; background: #4F46E5; color: white;
            padding: 12px 24px; border-radius: 8px; text-decoration: none; font-weight: 600; }}
        .actions {{ margin-bottom: 24px; }}
        .actions p {{ margin-top: 12px; color: #6B7280; font-size: 14px; }}
        @media (max-width: 640px) {{
            .container {{
                padding: 24px;
            }}
            h1 {{
                font-size: 24px;
            }}
            .message {{
                font-size: 16px;
            }}
        }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""icon"">{icon}</div>
        <h1>{title}</h1>
        <p class=""message"">{message}</p>
        <p class=""description"">{description}</p>
        <div class=""actions""><a class=""login"" href=""{url}"">Go to Log In</a>{hint}</div>
        <div class=""footer"">
            <span class=""brand"">TaskMind</span> - Task Management System
        </div>
    </div>
</body>
</html>";
    }

    private static string GenerateResetPasswordForm(string? token, string? error)
    {
        var errorHtml = !string.IsNullOrEmpty(error) 
            ? $@"<div class=""error"">{error}</div>" 
            : "";

        return $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Reset Password - TaskMind</title>
    <style>
        * {{
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }}
        body {{
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
        }}
        .container {{
            background: white;
            border-radius: 16px;
            box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1);
            max-width: 500px;
            width: 100%;
            padding: 40px;
        }}
        h1 {{
            color: #1F2937;
            font-size: 28px;
            margin-bottom: 8px;
            font-weight: 600;
            text-align: center;
        }}
        .subtitle {{
            color: #6B7280;
            font-size: 14px;
            margin-bottom: 32px;
            text-align: center;
        }}
        .form-group {{
            margin-bottom: 24px;
        }}
        label {{
            display: block;
            color: #374151;
            font-size: 14px;
            font-weight: 500;
            margin-bottom: 8px;
        }}
        input {{
            width: 100%;
            padding: 12px 16px;
            border: 1px solid #D1D5DB;
            border-radius: 8px;
            font-size: 16px;
            transition: border-color 0.15s;
        }}
        input:focus {{
            outline: none;
            border-color: #4F46E5;
            box-shadow: 0 0 0 3px rgba(79, 70, 229, 0.1);
        }}
        button {{
            width: 100%;
            padding: 12px 24px;
            background-color: #4F46E5;
            color: white;
            border: none;
            border-radius: 8px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
            transition: background-color 0.15s;
        }}
        button:hover {{
            background-color: #4338CA;
        }}
        button:disabled {{
            background-color: #9CA3AF;
            cursor: not-allowed;
        }}
        .error {{
            background-color: #FEE2E2;
            color: #991B1B;
            padding: 12px;
            border-radius: 8px;
            margin-bottom: 24px;
            font-size: 14px;
        }}
        .success {{
            background-color: #D1FAE5;
            color: #065F46;
            padding: 12px;
            border-radius: 8px;
            margin-bottom: 24px;
            font-size: 14px;
        }}
        .footer {{
            border-top: 1px solid #E5E7EB;
            padding-top: 24px;
            margin-top: 32px;
            text-align: center;
            color: #9CA3AF;
            font-size: 12px;
        }}
        .brand {{
            color: #4F46E5;
            font-weight: 600;
        }}
        #message {{
            display: none;
        }}
    </style>
</head>
<body>
    <div class=""container"">
        <h1>Reset Your Password</h1>
        <p class=""subtitle"">Enter your new password below</p>
        
        {errorHtml}
        <div id=""message""></div>
        
        <form id=""resetForm"">
            <input type=""hidden"" id=""token"" value=""{token}"">
            
            <div class=""form-group"">
                <label for=""newPassword"">New Password</label>
                <input type=""password"" id=""newPassword"" required 
                       placeholder=""Enter new password"" 
                       minlength=""8"">
            </div>
            
            <div class=""form-group"">
                <label for=""confirmPassword"">Confirm Password</label>
                <input type=""password"" id=""confirmPassword"" required 
                       placeholder=""Confirm new password"" 
                       minlength=""8"">
            </div>
            
            <button type=""submit"" id=""submitBtn"">Reset Password</button>
        </form>
        
        <div class=""footer"">
            <span class=""brand"">TaskMind</span> - Task Management System
        </div>
    </div>
    
    <script>
        document.getElementById('resetForm').addEventListener('submit', async (e) => {{
            e.preventDefault();
            
            const token = document.getElementById('token').value;
            const newPassword = document.getElementById('newPassword').value;
            const confirmPassword = document.getElementById('confirmPassword').value;
            const messageDiv = document.getElementById('message');
            const submitBtn = document.getElementById('submitBtn');
            
            messageDiv.style.display = 'none';
            
            if (newPassword !== confirmPassword) {{
                messageDiv.className = 'error';
                messageDiv.textContent = 'Passwords do not match';
                messageDiv.style.display = 'block';
                return;
            }}
            
            submitBtn.disabled = true;
            submitBtn.textContent = 'Resetting...';
            
            try {{
                const response = await fetch('/api/v1/auth/reset-password', {{
                    method: 'POST',
                    headers: {{
                        'Content-Type': 'application/json'
                    }},
                    body: JSON.stringify({{
                        token: token,
                        newPassword: newPassword,
                        newPasswordConfirmation: confirmPassword
                    }})
                }});
                
                const data = await response.json();
                
                if (response.ok) {{
                    messageDiv.className = 'success';
                    messageDiv.textContent = 'Password reset successfully! You can now login with your new password.';
                    messageDiv.style.display = 'block';
                    document.getElementById('resetForm').style.display = 'none';
                }} else {{
                    messageDiv.className = 'error';
                    messageDiv.textContent = data.error?.message || 'Failed to reset password. Please try again.';
                    messageDiv.style.display = 'block';
                }}
            }} catch (error) {{
                messageDiv.className = 'error';
                messageDiv.textContent = 'Network error. Please try again.';
                messageDiv.style.display = 'block';
            }} finally {{
                submitBtn.disabled = false;
                submitBtn.textContent = 'Reset Password';
            }}
        }});
    </script>
</body>
</html>";
    }
}
