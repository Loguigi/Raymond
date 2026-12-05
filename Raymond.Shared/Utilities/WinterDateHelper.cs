using System.Globalization;

namespace Raymond.Shared.Utilities;

public static class WinterDateHelper
{
    /// <summary>
    /// Resolves a month/day to a concrete date in the given time zone's year context.
    /// January rolls over to the next year; all other months stay in the current year.
    /// </summary>
    public static bool TryGetWinterDate(TimeZoneInfo timeZone, int month, int day, out DateOnly date)
    {
        var todayLocal = TimeZoneHelper.GetCurrentDate(timeZone);
        var year = month == 1 ? todayLocal.Year + 1 : todayLocal.Year;

        return DateOnly.TryParse($"{year}-{month}-{day}", CultureInfo.InvariantCulture, out date);
    }
}
