using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.Platform;

/// <summary>A real lookup table for Egypt's cities/markazes, each belonging to one Governorate —
/// same reasoning and pattern as Governorate itself (DATABASE_DOCUMENTATION.md §7.1's long-deferred
/// "proposed" City lookup, finally built 2026-12-02). Seeded once in DbInitializer from
/// EgyptCitySeed; reference data only, nothing in the app lets anyone add/edit a row. Deliberately
/// still just city/markaz granularity, not full neighborhood/"حي" detail — confirmed 2026-12-01:
/// no single reliable open dataset covers that level for every governorate, only the big cities
/// (Cairo/Alexandria/Giza), so it was scoped out rather than half-built.</summary>
public class City : IEntity
{
    public Guid Id { get; set; }

    public Guid GovernorateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
