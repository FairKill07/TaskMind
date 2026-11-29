using System.Text.RegularExpressions;

namespace TaskMind.API.Services;

// A last check for explicit creation lists: when the model drops an item, surface
// the user's original words for clarification rather than inventing another task.
internal static class TaskListCoverage
{
    private static string Normalize(string value) =>
        Regex.Replace(value.ToLowerInvariant().Replace('ё','е'), @"[^\p{L}\p{N}]+", " ").Trim();

    // A bare weekday in the list header scopes every task unless an item
    // supplies its own date. More complex expressions stay with the interpreter.
    public static DateOnly? SharedWeekday(string request, DateOnly reference)
    {
        var parts=request.Split(':',2);
        if(parts.Length!=2 || !Regex.IsMatch(parts[0],@"\b(?:задач\p{L}*|tasks?)\b",RegexOptions.IgnoreCase) ||
            Regex.IsMatch(parts[1],@"\d|завтра|сегодня|понедельник|вторник|сред[ау]|четверг|пятниц|суббот|воскресень|today|tomorrow|day\b",RegexOptions.IgnoreCase))
            return null;
        string[] days=["воскресенье|sunday","понедельник|monday","вторник|tuesday","среду|wednesday","четверг|thursday","пятницу|friday","субботу|saturday"];
        for(var i=0;i<days.Length;i++)
            if(Regex.IsMatch(parts[0],@"^(?:создай|добавь|create|add)\s+(?:(?:\d+\s+)?(?:задач\p{L}*|tasks?)\s+)?(?:на|for|on)\s+(?:"+days[i]+@")(?:\s+(?:\d+\s+)?(?:задач\p{L}*|tasks?))?$",RegexOptions.IgnoreCase))
                return reference.AddDays((7+i-(int)reference.DayOfWeek)%7);
        return null;
    }

    public static string Complete(string request, string reply, IEnumerable<string> titles)
    {
        var colon = request.IndexOf(':');
        if (colon < 1 || !Regex.IsMatch(request[..colon],
                @"\b(?:создай|создайте|добавь|добавьте|запиши|create|add)\b", RegexOptions.IgnoreCase) ||
            !Regex.IsMatch(request[..colon], @"\b(?:задач\p{L}*|tasks?)\b", RegexOptions.IgnoreCase))
            return reply;

        var covered = Normalize(string.Join(" ; ", titles.Append(reply)));
        var items = Regex.Split(request[(colon+1)..], @"[,;\r\n]+|\s+(?:и|and)\s+", RegexOptions.IgnoreCase)
            .Select(s=>s.Trim(' ','.','!','?','-','•')).Where(s=>s.Length>0).Distinct().ToList();
        if (items.Count < 2) return reply;
        var missing = items.Where(s=>!covered.Contains(Normalize(s),StringComparison.Ordinal)).ToList();
        if (missing.Count==0) return reply;
        var names=string.Join("; ",missing.Select(s=>$"«{s}»"));
        return reply + (request.Any(c=>c is >= 'А' and <= 'я')
            ? $"\n\nУточни, нужны ли отдельные задачи для этих пунктов списка: {names}?"
            : $"\n\nShould these parts of your list be separate tasks: {names}?");
    }

    // A simple undifferentiated list of infinitives has enough structure to
    // preview verbatim. Do not infer extra actions from conditions, alternatives,
    // time constraints or an explicit hard limit.
    public static string[]? PlainActivities(string request)
    {
        var parts=request.Split(':',2);
        if(parts.Length!=2 || !Regex.IsMatch(parts[0],@"^(создай|добавь)\s",RegexOptions.IgnoreCase) ||
            !Regex.IsMatch(parts[0],@"\bзадач\p{L}*\b",RegexOptions.IgnoreCase) ||
            Regex.IsMatch(parts[1],@"[?()\d]") ||
            Regex.IsMatch(request,@"\b(только|ровно|первые|первых|максимум|выбери|если|кроме|или|либо|не|минут\p{L}*|час\p{L}*|приоритет\p{L}*)\b",RegexOptions.IgnoreCase))
            return null;
        var items=Regex.Split(parts[1],@"[,;\r\n]+|\s+и\s+(?=\p{L}+(?:ть|ться|ти|чь)\b)",RegexOptions.IgnoreCase)
            .Select(s=>s.Trim(' ','.','!','-','•')).Where(s=>s.Length>0).ToArray();
        return items.Length is >=2 and <=12 && items.All(s=>s.Length<=200 && Regex.IsMatch(s,@"^\p{L}+(?:ть|ться|ти|чь)\b",RegexOptions.IgnoreCase))
            ? items:null;
    }
}
