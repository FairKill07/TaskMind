namespace TaskMind.Application.Features.Analytics.DTOs;

public class AnalyticsSummaryResponse
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public double CompletionRate { get; set; }
    public int OverdueTasks { get; set; }
    public double HoursTracked { get; set; }
}

public class CompletionChartResponse
{
    public List<string> Labels { get; set; } = new();
    public List<int> Completed { get; set; } = new();
    public List<int> Created { get; set; } = new();
}

public class DailyLoadResponse
{
    public List<string> Dates { get; set; } = new();
    public List<double> LoadPercent { get; set; } = new();
}

public class CategoryAnalyticsItem
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public double HoursSpent { get; set; }
}

public class ByCategoryResponse
{
    public List<CategoryAnalyticsItem> Categories { get; set; } = new();
}
