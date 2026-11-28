namespace TaskMind.Application.Common.Interfaces;

public interface ITokenSettings
{
    int RefreshTokenExpirationDays { get; }
    int RefreshTokenRememberMeExpirationDays { get; }
}
