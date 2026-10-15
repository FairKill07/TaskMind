using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Analytics.DTOs;

namespace TaskMind.Application.Features.Analytics.Queries.GetCompletionChart;

public class GetCompletionChartQueryHandler : IRequestHandler<GetCompletionChartQuery, Result<CompletionChartResponse>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetCompletionChartQueryHandler(
        ITaskRepository taskRepository,
        ICurrentUserService currentUserService)
    {
        _taskRepository = taskRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<CompletionChartResponse>> Handle(GetCompletionChartQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<CompletionChartResponse>(Error.Unauthorized("User not authenticated"));
        }

        var now = request.Now ?? DateTime.UtcNow;
        var (startDate, endDate, labels) = GetDateRangeWithLabels(request.Period, now);

        var tasks = await _taskRepository.GetTasksInRangeAsync(userId, startDate, endDate, cancellationToken);

        var response = new CompletionChartResponse
        {
            Labels = labels,
            Completed = new List<int>(),
            Created = new List<int>()
        };

        foreach (var label in labels)
        {
            var (labelStart, labelEnd) = GetLabelDateRange(request.Period, label, startDate);

            var createdCount = tasks.Count(t => t.CreatedAt >= labelStart && t.CreatedAt < labelEnd);
            var completedCount = tasks.Count(t => 
                t.Status == Domain.Enums.TaskStatus.Done && 
                t.UpdatedAt >= labelStart && 
                t.UpdatedAt < labelEnd);

            response.Created.Add(createdCount);
            response.Completed.Add(completedCount);
        }

        return Result.Success(response);
    }

    private (DateTime startDate, DateTime endDate, List<string> labels) GetDateRangeWithLabels(string period, DateTime now)
    {
        return period.ToLower() switch
        {
            "day" => GetDayRange(now),
            "week" => GetWeekRange(now),
            "month" => GetMonthRange(now),
            "year" => GetYearRange(now),
            _ => GetWeekRange(now)
        };
    }

    private (DateTime, DateTime, List<string>) GetDayRange(DateTime now)
    {
        var labels = new List<string>();
        for (int i = 0; i < 24; i++)
        {
            labels.Add($"{i:D2}:00");
        }
        return (now.Date, now.Date.AddDays(1).AddTicks(-1), labels);
    }

    private (DateTime, DateTime, List<string>) GetWeekRange(DateTime now)
    {
        var startOfWeek = now.Date.AddDays(-(int)now.DayOfWeek);
        var labels = new List<string> { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
        return (startOfWeek, startOfWeek.AddDays(7).AddTicks(-1), labels);
    }

    private (DateTime, DateTime, List<string>) GetMonthRange(DateTime now)
    {
        var startOfMonth = new DateTime(now.Year, now.Month, 1);
        var daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
        var labels = Enumerable.Range(1, daysInMonth).Select(d => d.ToString()).ToList();
        return (startOfMonth, startOfMonth.AddMonths(1).AddTicks(-1), labels);
    }

    private (DateTime, DateTime, List<string>) GetYearRange(DateTime now)
    {
        var startOfYear = new DateTime(now.Year, 1, 1);
        var labels = new List<string> { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        return (startOfYear, new DateTime(now.Year, 12, 31, 23, 59, 59), labels);
    }

    private (DateTime, DateTime) GetLabelDateRange(string period, string label, DateTime baseDate)
    {
        return period.ToLower() switch
        {
            "day" => GetHourRange(label, baseDate),
            "week" => GetDayOfWeekRange(label, baseDate),
            "month" => GetDayOfMonthRange(label, baseDate),
            "year" => GetMonthOfYearRange(label, baseDate),
            _ => GetDayOfWeekRange(label, baseDate)
        };
    }

    private (DateTime, DateTime) GetHourRange(string hour, DateTime baseDate)
    {
        var hourNum = int.Parse(hour.Split(':')[0]);
        var start = baseDate.AddHours(hourNum);
        return (start, start.AddHours(1));
    }

    private (DateTime, DateTime) GetDayOfWeekRange(string dayName, DateTime startOfWeek)
    {
        var dayIndex = dayName switch
        {
            "Sun" => 0, "Mon" => 1, "Tue" => 2, "Wed" => 3,
            "Thu" => 4, "Fri" => 5, "Sat" => 6,
            _ => 0
        };
        var start = startOfWeek.AddDays(dayIndex);
        return (start, start.AddDays(1));
    }

    private (DateTime, DateTime) GetDayOfMonthRange(string day, DateTime startOfMonth)
    {
        var dayNum = int.Parse(day);
        var start = new DateTime(startOfMonth.Year, startOfMonth.Month, dayNum);
        return (start, start.AddDays(1));
    }

    private (DateTime, DateTime) GetMonthOfYearRange(string month, DateTime startOfYear)
    {
        var monthNum = month switch
        {
            "Jan" => 1, "Feb" => 2, "Mar" => 3, "Apr" => 4,
            "May" => 5, "Jun" => 6, "Jul" => 7, "Aug" => 8,
            "Sep" => 9, "Oct" => 10, "Nov" => 11, "Dec" => 12,
            _ => 1
        };
        var start = new DateTime(startOfYear.Year, monthNum, 1);
        return (start, start.AddMonths(1));
    }
}
