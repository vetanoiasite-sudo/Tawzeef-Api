using System.ComponentModel.DataAnnotations;
using Tawzeef.Domain.Common;

namespace Tawzeef.Application.Features.CommercialAdPackages;

public class CommercialAdPackageDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Which of the 3 placements this level unlocks (CommercialAdPlacementRules) — lets
    /// the office's package-management screen show "this package shows in: X, Y" without
    /// re-deriving the mapping on the frontend.</summary>
    public List<CommercialAdPlacement> Placements { get; set; } = [];
}

/// <summary>Confirmed 2026-12-06: name, level (= placements) and currency are fixed — the office
/// edits price and duration only.</summary>
public class UpdateCommercialAdPackageDto
{
    [Range(0.01, 1_000_000, ErrorMessage = "السعر لازم يكون قيمة صحيحة أكبر من صفر.")]
    public decimal Price { get; set; }

    [Range(1, 365, ErrorMessage = "مدة الباقة لازم تكون بين يوم و365 يوم.")]
    public int DurationDays { get; set; }
}