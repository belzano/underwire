// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Extensions;

using System.Text;
using System.Text.RegularExpressions;

public static partial class TimeSpanExtensions
{
    [GeneratedRegex(@"^((?<sign>[-+]))?((?<weeks>\d+)w)?((?<days>\d+)d)?((?<hours>\d+)h)?((?<minutes>\d+)m)?((?<seconds>\d+)s)?((?<millis>\d+)ms)?$",
                    RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.RightToLeft)]
    private static partial Regex TimeSpanRegex();

    public static TimeSpan? TryParseHumanReadable(string? input)
    {
        if (input is null)
        {
            return null;
        }

        string sanitizedInput = input.Replace(" ", string.Empty);
        var m = TimeSpanRegex().Match(sanitizedInput);
        if (!m.Success)
        {
            return null;
        }

        static long LongParse(string value) => long.Parse(value, provider: null);

        TimeSpan result = default;
        if (m.Groups["weeks"].Success)
        {
            result += TimeSpan.FromDays(7 * LongParse(m.Groups["weeks"].Value));
        }

        if (m.Groups["days"].Success)
        {
            result += TimeSpan.FromDays(LongParse(m.Groups["days"].Value));
        }

        if (m.Groups["hours"].Success)
        {
            result += TimeSpan.FromHours(LongParse(m.Groups["hours"].Value));
        }

        if (m.Groups["minutes"].Success)
        {
            result += TimeSpan.FromMinutes(LongParse(m.Groups["minutes"].Value));
        }

        if (m.Groups["seconds"].Success)
        {
            result += TimeSpan.FromSeconds(LongParse(m.Groups["seconds"].Value));
        }

        if (m.Groups["millis"].Success)
        {
            result += TimeSpan.FromMilliseconds(LongParse(m.Groups["millis"].Value));
        }

        if (m.Groups["sign"].Success &&
            m.Groups["sign"].Value == "-")
        {
            result = -result;
        }

        return result;
    }

    public static string ToHumanReadable(this TimeSpan value)
    {
        StringBuilder sb = new StringBuilder();

        if (value < TimeSpan.Zero)
        {
            sb.Append('-');
            value = -value;
        }

        if (value.Days > 0)
        {
            sb.Append($"{value.Days}d");
        }

        if (value.Hours > 0)
        {
            sb.Append($"{value.Hours}h");
        }

        if (value.Minutes > 0)
        {
            sb.Append($"{value.Minutes}m");
        }

        if (value.Seconds > 0)
        {
            sb.Append($"{value.Seconds}s");
        }

        if (value.Milliseconds > 0)
        {
            sb.Append($"{value.Milliseconds}ms");
        }

        return sb.ToString();
    }
}
