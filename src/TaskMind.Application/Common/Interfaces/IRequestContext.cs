namespace TaskMind.Application.Common.Interfaces;

/// <summary>
/// Correlation information for logs. It never contains prompts or task data.
/// </summary>
public interface IRequestContext
{
    string RequestId { get; }
}
