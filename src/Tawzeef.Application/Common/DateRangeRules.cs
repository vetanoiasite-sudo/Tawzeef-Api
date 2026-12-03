namespace Tawzeef.Application.Common;

/// <summary>Confirmed 2026-12-03: year/month fields (graduation year, course year/month) had no
/// server-side range, so the API stored values no screen can show (year 3, month 40). The
/// frontend's year pickers offer the last 80 years up to the current one (shared/lib/yearOptions);
/// these rules mirror that, with a little slack on the old end.</summary>
public static class DateRangeRules
{
    public const int MinYear = 1940;

    public static string? ValidateYear(int? year, string label)
    {
        if (year is null) return null;
        var currentYear = DateTime.UtcNow.Year;
        return year < MinYear || year > currentYear ? $"{label} لازم تكون بين {MinYear} و{currentYear}." : null;
    }

    public static string? ValidateMonth(int? month, int? year, string label)
    {
        if (month is null) return null;
        if (month is < 1 or > 12) return $"{label} لازم يكون من 1 لـ 12.";
        var now = DateTime.UtcNow;
        return year == now.Year && month > now.Month ? $"{label} مينفعش يكون في المستقبل." : null;
    }
}
