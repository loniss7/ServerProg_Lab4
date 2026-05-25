using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;

namespace ServerProg_Lab5.Services;

public static class ContentFormatter
{
    private const int MaxTagLength = 64;
    private static readonly Regex TagRegex = new(
        @"(?<![\p{L}\p{N}_])#([\p{L}\p{N}_]{1,64})",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static string FormatRelativeTime(DateTime createdAtUtc)
    {
        var now = DateTime.UtcNow;
        var created = createdAtUtc.Kind == DateTimeKind.Utc ? createdAtUtc : DateTime.SpecifyKind(createdAtUtc, DateTimeKind.Utc);
        var delta = now - created;

        if (delta.TotalMinutes < 1)
        {
            return "just now";
        }

        if (delta.TotalHours < 1)
        {
            return $"{Math.Max(1, (int)delta.TotalMinutes)}min";
        }

        if (delta.TotalDays < 1)
        {
            return $"{(int)delta.TotalHours}h";
        }

        if (delta.TotalDays < 7)
        {
            return $"{(int)delta.TotalDays}d";
        }

        return created.ToLocalTime().ToString("dd MMM", CultureInfo.InvariantCulture);
    }

    public static string HighlightTags(string content)
    {
        var safe = HtmlEncoder.Default.Encode(content ?? string.Empty);
        safe = safe.Replace("\r\n", "\n").Replace("\n", "<br/>");

        return TagRegex.Replace(safe, match =>
        {
            var tag = match.Groups[1].Value;
            if (!TryNormalizeTag(tag, out var normalized))
            {
                return match.Value;
            }

            return $"<a href=\"/ponds/{normalized}\" class=\"font-semibold text-swamp-700 underline decoration-swamp-300 underline-offset-2 hover:text-swamp-500\">#{tag}</a>";
        });
    }

    public static IEnumerable<string> ExtractTags(string content)
    {
        return TagRegex.Matches(content ?? string.Empty)
            .Select(m => m.Groups[1].Value)
            .Select(NormalizeTag)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.Ordinal);
    }

    public static string NormalizeTag(string? rawTag)
    {
        if (!TryNormalizeTag(rawTag, out var normalized))
        {
            return string.Empty;
        }

        return normalized;
    }

    public static bool TryNormalizeTag(string? rawTag, out string normalized)
    {
        normalized = string.Empty;
        if (string.IsNullOrWhiteSpace(rawTag))
        {
            return false;
        }

        var candidate = rawTag.Trim();
        if (candidate.StartsWith('#'))
        {
            candidate = candidate[1..];
        }

        if (candidate.Length == 0 || candidate.Length > MaxTagLength)
        {
            return false;
        }

        if (!Regex.IsMatch(candidate, @"^[\p{L}\p{N}_]+$", RegexOptions.CultureInvariant))
        {
            return false;
        }

        normalized = candidate.ToLowerInvariant();
        return true;
    }
}
