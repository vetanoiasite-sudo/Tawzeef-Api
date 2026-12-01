using System.Globalization;

namespace Tawzeef.Application.Common;

/// <summary>Formats a date/time for a notification message body — confirmed 2026-12-02: a
/// Notification's Message is a plain stored string, rendered to the user exactly as written at
/// creation time (never reformatted client-side later), so it has to already read naturally in
/// Arabic here. Egyptian-colloquial month/day names (ar-EG), not the raw sortable
/// "yyyy-MM-dd HH:mm" format several notification call sites used before this existed.</summary>
public static class ArabicDateFormatter
{
    private static readonly CultureInfo ArEg = CultureInfo.GetCultureInfo("ar-EG");

    public static string FormatDateTime(DateTime value) => value.ToString("d MMMM yyyy، h:mm tt", ArEg);
}
