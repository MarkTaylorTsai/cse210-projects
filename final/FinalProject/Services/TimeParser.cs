using System.Globalization;

namespace PersonalAssistance.Services;

public static class TimeParser
{
    private static readonly string[] Formats = { "yyyy-MM-dd HH:mm", "yyyy-MM-dd H:mm", "HH:mm", "H:mm" };

    /// <summary>
    /// Reads either a number of minutes from now ("30") or a time ("2026-12-20 18:30", or "18:30" for today).
    /// </summary>
    public static bool TryParse(string text, DateTime now, out DateTime result)
    {
        text = text.Trim();
        if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int minutes) && minutes <= 60 * 24 * 365)
        {
            result = now.AddMinutes(minutes);
            return true;
        }

        if (DateTime.TryParseExact(text, Formats, CultureInfo.InvariantCulture, DateTimeStyles.NoCurrentDateDefault, out DateTime parsed))
        {
            // A time with no date means today.
            result = parsed.Date == DateTime.MinValue.Date ? now.Date + parsed.TimeOfDay : parsed;
            return true;
        }

        result = default;
        return false;
    }
}
