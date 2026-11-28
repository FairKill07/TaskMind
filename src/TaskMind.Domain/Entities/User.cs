using TaskMind.Domain.Common;
using TaskMind.Domain.ValueObjects;

namespace TaskMind.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; private set; }
    public Email Email { get; private set; }
    public string PasswordHash { get; private set; }
    public DateTime? EmailVerifiedAt { get; private set; }
    public TimeOnly WorkingHoursStart { get; private set; }
    public TimeOnly WorkingHoursEnd { get; private set; }
    public DateTime TermsAcceptedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private User() { }

    public User(
        string fullName,
        Email email,
        string passwordHash,
        TimeOnly? workingHoursStart = null,
        TimeOnly? workingHoursEnd = null)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name cannot be empty", nameof(fullName));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be empty", nameof(passwordHash));

        FullName = fullName;
        Email = email;
        PasswordHash = passwordHash;
        WorkingHoursStart = workingHoursStart ?? new TimeOnly(9, 0);
        WorkingHoursEnd = workingHoursEnd ?? new TimeOnly(18, 0);
        TermsAcceptedAt = DateTime.UtcNow;
        CreatedAt = DateTime.UtcNow;

        ValidateWorkingHours();
    }

    public void UpdateProfile(string fullName, TimeOnly workingHoursStart, TimeOnly workingHoursEnd)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name cannot be empty", nameof(fullName));

        FullName = fullName;
        WorkingHoursStart = workingHoursStart;
        WorkingHoursEnd = workingHoursEnd;

        ValidateWorkingHours();
    }

    public void UpdatePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("Password hash cannot be empty", nameof(newPasswordHash));

        PasswordHash = newPasswordHash;
    }

    public void VerifyEmail()
    {
        if (EmailVerifiedAt.HasValue)
            throw new InvalidOperationException("Email is already verified");

        EmailVerifiedAt = DateTime.UtcNow;
    }

    public bool IsEmailVerified() => EmailVerifiedAt.HasValue;

    public int GetWorkingHoursInMinutes()
    {
        return (int)(WorkingHoursEnd - WorkingHoursStart).TotalMinutes;
    }

    private void ValidateWorkingHours()
    {
        if (WorkingHoursEnd <= WorkingHoursStart)
            throw new ArgumentException("Working hours end must be greater than start");
    }
}
