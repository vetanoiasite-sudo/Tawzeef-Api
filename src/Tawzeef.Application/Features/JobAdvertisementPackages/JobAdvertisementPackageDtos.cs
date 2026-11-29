using System.ComponentModel.DataAnnotations;

namespace Tawzeef.Application.Features.JobAdvertisementPackages;

public class JobAdvertisementPackageDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = string.Empty;

    /// <summary>Null means unlimited.</summary>
    public int? CvViewLimit { get; set; }

    public int DurationDays { get; set; }
    public bool IsActive { get; set; }
}

public class CreateJobAdvertisementPackageDto
{
    [Required(ErrorMessage = "اسم الباقة مطلوب."), MaxLength(100, ErrorMessage = "اسم الباقة طويل أكتر من اللازم.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "مستوى الباقة لازم يكون بين 1 و100.")]
    public int Level { get; set; }

    [Range(0.01, 1_000_000, ErrorMessage = "السعر لازم يكون قيمة صحيحة أكبر من صفر.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "العملة مطلوبة."), MaxLength(3, ErrorMessage = "رمز العملة لازم يكون 3 حروف بالكتير.")]
    public string Currency { get; set; } = "EGP";

    /// <summary>Null means unlimited.</summary>
    [Range(1, 100_000, ErrorMessage = "حد مشاهدة السيرة الذاتية لازم يكون رقم موجب.")]
    public int? CvViewLimit { get; set; }

    [Range(1, 365, ErrorMessage = "مدة الباقة لازم تكون بين يوم و365 يوم.")]
    public int DurationDays { get; set; }
}

public class UpdateJobAdvertisementPackageDto
{
    [Required(ErrorMessage = "اسم الباقة مطلوب."), MaxLength(100, ErrorMessage = "اسم الباقة طويل أكتر من اللازم.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "مستوى الباقة لازم يكون بين 1 و100.")]
    public int Level { get; set; }

    [Range(0.01, 1_000_000, ErrorMessage = "السعر لازم يكون قيمة صحيحة أكبر من صفر.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "العملة مطلوبة."), MaxLength(3, ErrorMessage = "رمز العملة لازم يكون 3 حروف بالكتير.")]
    public string Currency { get; set; } = "EGP";

    [Range(1, 100_000, ErrorMessage = "حد مشاهدة السيرة الذاتية لازم يكون رقم موجب.")]
    public int? CvViewLimit { get; set; }

    [Range(1, 365, ErrorMessage = "مدة الباقة لازم تكون بين يوم و365 يوم.")]
    public int DurationDays { get; set; }
}
