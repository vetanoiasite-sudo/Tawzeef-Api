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

public class CreateCommercialAdPackageDto
{
    [Required(ErrorMessage = "اسم الباقة مطلوب."), MaxLength(100, ErrorMessage = "اسم الباقة طويل أكتر من اللازم.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "مستوى الباقة لازم يكون بين 1 و100.")]
    public int Level { get; set; }

    [Range(0.01, 1_000_000, ErrorMessage = "السعر لازم يكون قيمة صحيحة أكبر من صفر.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "العملة مطلوبة."), MaxLength(3, ErrorMessage = "رمز العملة لازم يكون 3 حروف بالكتير.")]
    public string Currency { get; set; } = "EGP";

    [Range(1, 365, ErrorMessage = "مدة الباقة لازم تكون بين يوم و365 يوم.")]
    public int DurationDays { get; set; }
}

public class UpdateCommercialAdPackageDto
{
    [Required(ErrorMessage = "اسم الباقة مطلوب."), MaxLength(100, ErrorMessage = "اسم الباقة طويل أكتر من اللازم.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "مستوى الباقة لازم يكون بين 1 و100.")]
    public int Level { get; set; }

    [Range(0.01, 1_000_000, ErrorMessage = "السعر لازم يكون قيمة صحيحة أكبر من صفر.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "العملة مطلوبة."), MaxLength(3, ErrorMessage = "رمز العملة لازم يكون 3 حروف بالكتير.")]
    public string Currency { get; set; } = "EGP";

    [Range(1, 365, ErrorMessage = "مدة الباقة لازم تكون بين يوم و365 يوم.")]
    public int DurationDays { get; set; }
}
