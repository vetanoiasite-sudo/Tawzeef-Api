using System.Security.Cryptography;
using System.Text;

namespace Tawzeef.Application.Common;

/// <summary>Audit 🟡 (2026-12-03): replacing a photo/logo kept the old one on screen until a
/// refresh — the URL never changed, and the frontend only re-fetched when "has a photo" flipped.
/// Every upload gets a new storage key, so a short hash of it is a version that changes exactly
/// when the file does (without exposing the storage key itself).</summary>
public static class FileVersion
{
    public static string? Of(string? storageKey)
    {
        if (string.IsNullOrEmpty(storageKey)) return null;
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(storageKey));
        return Convert.ToHexString(hash, 0, 6).ToLowerInvariant();
    }

    /// <summary>A public logo path with the version appended (the endpoint ignores the query).</summary>
    public static string? Url(string path, string? storageKey)
        => storageKey is null ? null : $"{path}?v={Of(storageKey)}";
}
