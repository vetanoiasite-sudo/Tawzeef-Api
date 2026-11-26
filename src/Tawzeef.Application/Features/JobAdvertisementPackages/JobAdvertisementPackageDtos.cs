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
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Level { get; set; }

    [Range(0.01, 1_000_000)]
    public decimal Price { get; set; }

    [Required, MaxLength(3)]
    public string Currency { get; set; } = "EGP";

    /// <summary>Null means unlimited.</summary>
    [Range(1, 100_000)]
    public int? CvViewLimit { get; set; }

    [Range(1, 365)]
    public int DurationDays { get; set; }
}

public class UpdateJobAdvertisementPackageDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Level { get; set; }

    [Range(0.01, 1_000_000)]
    public decimal Price { get; set; }

    [Required, MaxLength(3)]
    public string Currency { get; set; } = "EGP";

    [Range(1, 100_000)]
    public int? CvViewLimit { get; set; }

    [Range(1, 365)]
    public int DurationDays { get; set; }
}
