namespace TaskMind.Domain.ValueObjects;

public sealed class TimeRange : IEquatable<TimeRange>
{
    public TimeOnly Start { get; }
    public TimeOnly End { get; }

    private TimeRange(TimeOnly start, TimeOnly end)
    {
        Start = start;
        End = end;
    }

    public static TimeRange Create(TimeOnly start, TimeOnly end)
    {
        if (end <= start)
            throw new ArgumentException("End time must be greater than start time");

        return new TimeRange(start, end);
    }

    public int GetDurationInMinutes()
    {
        return (int)(End - Start).TotalMinutes;
    }

    public bool Equals(TimeRange? other)
    {
        if (other is null) return false;
        return Start == other.Start && End == other.End;
    }

    public override bool Equals(object? obj) => obj is TimeRange range && Equals(range);

    public override int GetHashCode() => HashCode.Combine(Start, End);

    public override string ToString() => $"{Start:HH:mm} - {End:HH:mm}";
}
