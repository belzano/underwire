// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Extensions;

using System.Globalization;

public static class DateTimeExt
{
    public static string ToIso8601(this DateTime date)
    {
        return date.ToString("o", CultureInfo.InvariantCulture);
    }
}
