using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Tawzeef.Infrastructure.Persistence;

/// <summary>Confirmed 2026-12-03 (full-project audit): every DateTime in this app is stored as UTC
/// (DateTime.UtcNow everywhere), but SQL Server's datetime2 has no kind, so EF read values back as
/// DateTimeKind.Unspecified. System.Text.Json then wrote them without a trailing "Z", and the
/// browser parsed "2026-12-01T08:00:00" as LOCAL time — every date read back from the DB showed
/// 2–3 hours early (an interview booked for 10:00 Cairo reappeared as 08:00 after a reload).
/// Reading marks the value as UTC; writing normalizes any Local value to UTC.</summary>
public sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : v,
    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
