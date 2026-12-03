using System.Text.RegularExpressions;

namespace Tawzeef.Application.Features.Employers;

/// <summary>Confirmed 2026-12-03 (product owner): the website/page link is optional; the
/// recruitment officer's name + phone are required from the employer, email optional. Shared by
/// registration, the employer's own profile edit and the office's correction form.</summary>
internal static partial class EmployerContactRules
{
    [GeneratedRegex(@"^\+?[0-9]{8,15}$")]
    private static partial Regex PhonePattern();

    /// <summary>Accepts "example.com" or "facebook.com/page" as well as a full URL — stores it with
    /// https:// so it's always a working link. Empty → null.</summary>
    public static (string? Value, string? Error) NormalizeWebsite(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return (null, null);
        var value = raw.Trim();
        if (!value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !value.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            value = "https://" + value;

        return Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && uri.Host.Contains('.')
            && value.Length <= 300
                ? (value, null)
                : (null, "لينك الموقع أو الصفحة مش صحيح.");
    }

    public static bool IsValidPhone(string? phone) => phone is not null && PhonePattern().IsMatch(phone.Trim());

    /// <summary>Name + phone required (employer-side only — the office may not know them).</summary>
    public static string? ValidateHiringContact(string? name, string? phone)
    {
        if (string.IsNullOrWhiteSpace(name)) return "اسم مسئول التوظيف مطلوب.";
        if (string.IsNullOrWhiteSpace(phone)) return "رقم مسئول التوظيف مطلوب.";
        return null;
    }

    public static string? ValidatePhoneIfPresent(string? phone)
        => string.IsNullOrWhiteSpace(phone) || IsValidPhone(phone) ? null : "رقم مسئول التوظيف مش صحيح.";
}
