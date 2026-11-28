using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskMind.API.Controllers;

[ApiController, Authorize, Route("api/v1/ai/task-breakdown")]
public class TaskBreakdownController(IConfiguration config, IHttpClientFactory clients) : ControllerBase
{
    public record RequestDto([property: Required, StringLength(2000)] string Prompt);
    public record Proposal(string Title, int Minutes, string Priority);
    private record Plan(List<Proposal>? Subtasks);

    [HttpPost]
    public async Task<IActionResult> Generate(RequestDto input, CancellationToken ct)
    {
        var key = config["AI:ApiKey"];
        if (string.IsNullOrWhiteSpace(key))
            return Problem(statusCode: 503, detail: "AI generation is not configured on the server.");

        var client = clients.CreateClient("TaskBreakdown");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        var request = new {
            model = config["AI:Model"] ?? "gpt-4o-mini",
            response_format = new { type = "json_object" },
            messages = new[] {
                new { role = "system", content = """Break the user's task into 1 to 12 actionable subtasks in their language. Return only JSON: {"subtasks":[{"title":"...","minutes":30,"priority":"High"}]}. Use High, Medium or Low. Use positive minutes, concise titles and realistic estimates.""" },
                new { role = "user", content = input.Prompt }
            }
        };
        try
        {
            using var response = await client.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", request, ct);
            response.EnsureSuccessStatusCode();
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            var content = json.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            var plan = JsonSerializer.Deserialize<Plan>(content ?? "", JsonSerializerOptions.Web);
            if (plan?.Subtasks is not { Count: > 0 and <= 12 } rows ||
                rows.Any(t => t is null || string.IsNullOrWhiteSpace(t.Title) || t.Title.Length > 200 ||
                    t.Minutes <= 0 || t.Priority is not ("High" or "Medium" or "Low")))
                return Problem(statusCode: 502, detail: "Invalid AI response. Try generating again.");
            return Ok(rows);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        { return Problem(statusCode: 504, detail: "Generation timed out. Try again."); }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException)
        { return Problem(statusCode: 502, detail: "AI generation failed. Try again."); }
    }
}
