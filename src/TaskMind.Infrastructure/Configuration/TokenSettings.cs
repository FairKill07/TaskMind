using TaskMind.Application.Common.Interfaces;

namespace TaskMind.Infrastructure.Configuration;

public class TokenSettings : ITokenSettings
{
    public int RefreshTokenExpirationDays { get; set; } = 7;
    public int RefreshTokenRememberMeExpirationDays { get; set; } = 30;
}
