using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Analytics.DTOs;

namespace TaskMind.Application.Features.Analytics.Queries.GetDailyLoad;

public class GetDailyLoadQueryHandler : IRequestHandler<GetDailyLoadQuery, Result<DailyLoadResponse>>
{
    private readonly IEventRepository _eventRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetDailyLoadQueryHandler(
        IEventRepository eventRepository,
        IUserRepository userRepository,
        ICurrentUserService currentUserService)
    {
        _eventRepository = eventRepository;
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<DailyLoadResponse>> Handle(GetDailyLoadQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<DailyLoadResponse>(Error.Unauthorized("User not authenticated"));
        }

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            return Result.Failure<DailyLoadResponse>(Error.NotFound("User", userId));
        }

        var now = request.Now ?? DateTime.UtcNow;
        var dates = GetDatesForPeriod(request.Period, now);

        var response = new DailyLoadResponse
        {
            Dates = new List<string>(),
            LoadPercent = new List<double>()
        };

        foreach (var date in dates)
        {
            var events = await _eventRepository.GetEventsByDateAsync(userId, date, cancellationToken);
            
            var totalMinutes = 0;
            foreach (var evt in events)
            {
                if (evt.IsAllDay)
                {
                    var workingMinutes = user.GetWorkingHoursInMinutes();
                    totalMinutes += workingMinutes;
                }
                else if (evt.StartTime.HasValue && evt.EndTime.HasValue)
                {
                    var duration = evt.EndTime.Value - evt.StartTime.Value;
                    totalMinutes += (int)duration.TotalMinutes;
                }
            }

            var workingMinutesPerDay = user.GetWorkingHoursInMinutes();
            var loadPercent = workingMinutesPerDay > 0 ? Math.Round((double)totalMinutes / workingMinutesPerDay * 100, 1) : 0;

            response.Dates.Add(date.ToString("yyyy-MM-dd"));
            response.LoadPercent.Add(loadPercent);
        }

        return Result.Success(response);
    }

    private List<DateTime> GetDatesForPeriod(string period, DateTime now)
    {
        return period.ToLower() switch
        {
            "day" => new List<DateTime> { now.Date },
            "week" => GetWeekDates(now),
            "month" => GetMonthDates(now),
            "year" => GetYearDates(now),
            _ => GetWeekDates(now)
        };
    }

    private List<DateTime> GetWeekDates(DateTime now)
    {
        var startOfWeek = now.Date.AddDays(-(int)now.DayOfWeek);
        return Enumerable.Range(0, 7).Select(i => startOfWeek.AddDays(i)).ToList();
    }

    private List<DateTime> GetMonthDates(DateTime now)
    {
        var startOfMonth = new DateTime(now.Year, now.Month, 1);
        var daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
        return Enumerable.Range(0, daysInMonth).Select(i => startOfMonth.AddDays(i)).ToList();
    }

    private List<DateTime> GetYearDates(DateTime now)
    {
        var dates = new List<DateTime>();
        for (int month = 1; month <= 12; month++)
        {
            dates.Add(new DateTime(now.Year, month, 1));
        }
        return dates;
    }
}
