using System.Text;
using System.Text.RegularExpressions;

namespace TaskMind.Application.Common;

public static class TaskTitlePolicy
{
    public const string Message = "Use a neutral task title without profanity.";
    // Match word families, not arbitrary substrings in names or ordinary words.
    private static readonly Regex Profanity = new(
        @"\b(?:(?:на|по|за|от|до|вы|раз|про|при)?(?:ху[йеяёю]\p{L}*|пизд\p{L}*|[её]б(?:а|у|и|ну|л|ан|уч)\p{L}*)|бля(?:д\p{L}*|ть|ха)?|бляд\p{L}*|блять|(?:mother)?fuck\p{L}*|bullshit|shit(?:ty|ting|s)?|сука|суки)\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

    public static bool IsNeutral(string? title) => title is not null &&
        !Profanity.IsMatch(title.Normalize(NormalizationForm.FormKC));
}
