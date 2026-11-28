using System.Text.Json;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Planner.Abstractions;
using TaskMind.Application.Features.Planner.DTOs;
using TaskMind.Application.Features.Planner.Models;

namespace TaskMind.Application.Features.Planner.Assistant;

/// <summary>
/// Validates the AI intent: JSON schema, allowed operations, identifiers and ranges.
/// Unknown or repeated identifiers are rejected with invalid_ai_response.
/// </summary>
public sealed class PlanValidator
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip
    };

    public Result<ValidatedIntent> Validate(
        string? rawText,
        PlannerSnapshot snapshot,
        AiRequestKind kind)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var json = JsonTextExtractor.Extract(rawText);
        if (string.IsNullOrWhiteSpace(json))
        {
            return Result.Failure<ValidatedIntent>(
                Error.InvalidAiResponse("The AI response was empty."));
        }

        AiIntent? intent;
        try
        {
            intent = JsonSerializer.Deserialize<AiIntent>(json, JsonOptions);
        }
        catch (JsonException)
        {
            return Result.Failure<ValidatedIntent>(
                Error.InvalidAiResponse("The AI response was not valid JSON."));
        }

        if (intent is null)
        {
            return Result.Failure<ValidatedIntent>(
                Error.InvalidAiResponse("The AI response was not a JSON object."));
        }

        var taskIds = snapshot.Tasks.Select(t => t.Id).ToHashSet();
        var eventIds = snapshot.Events.Select(e => e.Id).ToHashSet();

        var insights = new List<InsightDto>();

        if (intent.Insights is not null)
        {
            foreach (var insight in intent.Insights)
            {
                if (string.IsNullOrWhiteSpace(insight.Type) || string.IsNullOrWhiteSpace(insight.Message))
                {
                    continue;
                }

                var parsedTaskIds = new List<Guid>();
                foreach (var rawId in insight.TaskIds ?? Enumerable.Empty<string>())
                {
                    if (!Guid.TryParse(rawId, out var taskId) || !taskIds.Contains(taskId))
                    {
                        return UnknownTask();
                    }

                    parsedTaskIds.Add(taskId);
                }

                var parsedEventIds = new List<Guid>();
                foreach (var rawId in insight.EventIds ?? Enumerable.Empty<string>())
                {
                    if (!Guid.TryParse(rawId, out var eventId) || !eventIds.Contains(eventId))
                    {
                        return UnknownEvent();
                    }

                    parsedEventIds.Add(eventId);
                }

                insights.Add(new InsightDto(
                    Truncate(insight.Type.Trim(), 40)!,
                    Truncate(insight.Message.Trim(), 500)!,
                    parsedTaskIds.Count > 0 ? parsedTaskIds : null,
                    parsedEventIds.Count > 0 ? parsedEventIds : null));
            }
        }

        var order = new List<Guid>();
        var seenOrder = new HashSet<Guid>();
        foreach (var rawId in intent.Order ?? Enumerable.Empty<string>())
        {
            if (!Guid.TryParse(rawId, out var taskId) || !taskIds.Contains(taskId))
            {
                return UnknownTask();
            }

            if (!seenOrder.Add(taskId))
            {
                return Result.Failure<ValidatedIntent>(
                    Error.InvalidAiResponse("The AI response repeated a task ID in the order."));
            }

            order.Add(taskId);
        }

        var preferredWindows = new List<ValidatedPreferredWindow>();
        var seenPreferred = new HashSet<Guid>();
        foreach (var window in intent.PreferredWindows ?? Enumerable.Empty<AiPreferredWindow>())
        {
            if (!Guid.TryParse(window.TaskId, out var taskId) || !taskIds.Contains(taskId))
            {
                return UnknownTask();
            }

            if (!seenPreferred.Add(taskId))
            {
                return Result.Failure<ValidatedIntent>(
                    Error.InvalidAiResponse("The AI response repeated a task ID in preferredWindows."));
            }

            if (!IsValidWindow(window.StartMinute, window.EndMinute))
            {
                return InvalidWindow();
            }

            preferredWindows.Add(new ValidatedPreferredWindow(taskId, window.StartMinute, window.EndMinute));
        }

        var avoidWindows = new List<MinuteInterval>();
        foreach (var window in intent.AvoidWindows ?? Enumerable.Empty<AiAvoidWindow>())
        {
            if (!IsValidWindow(window.StartMinute, window.EndMinute))
            {
                return InvalidWindow();
            }

            avoidWindows.Add(new MinuteInterval(window.StartMinute, window.EndMinute));
        }

        var changeReasons = new Dictionary<Guid, string>();
        foreach (var changeReason in intent.ChangeReasons ?? Enumerable.Empty<AiChangeReason>())
        {
            if (!Guid.TryParse(changeReason.TaskId, out var taskId) || !taskIds.Contains(taskId))
            {
                return UnknownTask();
            }

            if (!string.IsNullOrWhiteSpace(changeReason.Reason))
            {
                changeReasons[taskId] = Truncate(changeReason.Reason.Trim(), 300)!;
            }
        }

        // analyze must not carry scheduling operations; ignore them defensively.
        if (kind == AiRequestKind.Analysis)
        {
            order.Clear();
            preferredWindows.Clear();
            avoidWindows.Clear();
            changeReasons.Clear();
        }

        return Result.Success(new ValidatedIntent(
            Truncate(intent.Summary?.Trim(), 1000),
            insights,
            order,
            preferredWindows,
            avoidWindows,
            changeReasons,
            intent.Feasible ?? true,
            Truncate(intent.Reason?.Trim(), 500)));
    }

    private static bool IsValidWindow(int startMinute, int endMinute)
    {
        return startMinute >= 0 && endMinute <= 24 * 60 && startMinute < endMinute;
    }

    private static Result<ValidatedIntent> UnknownTask() =>
        Result.Failure<ValidatedIntent>(
            Error.InvalidAiResponse("The AI response referenced an unknown task."));

    private static Result<ValidatedIntent> UnknownEvent() =>
        Result.Failure<ValidatedIntent>(
            Error.InvalidAiResponse("The AI response referenced an unknown event."));

    private static Result<ValidatedIntent> InvalidWindow() =>
        Result.Failure<ValidatedIntent>(
            Error.InvalidAiResponse("The AI response contained an invalid time window."));

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
