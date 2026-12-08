using System.ComponentModel.DataAnnotations;

namespace Tawzeef.Application.Features.DataEntry;

/// <summary>The first step of registering a worker (2026-12-08) — the account itself. Everything
/// else a job seeker fills in (personal/job data, languages, courses, experiences, documents) is
/// then saved through the worker-scoped endpoints, exactly like the job seeker's own "me" ones.
/// No email and no OTP: the worker signs in with their national ID.</summary>
public class CreateDataEntryWorkerDto
{
    [Required(ErrorMessage = "الاسم الكامل مطلوب."), MaxLength(200, ErrorMessage = "الاسم طويل أكتر من اللازم.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "الرقم القومي مطلوب."), RegularExpression(@"^\d{14}$", ErrorMessage = "الرقم القومي لازم يكون 14 رقم بالظبط.")]
    public string NationalId { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الموبايل مطلوب."), MaxLength(30, ErrorMessage = "رقم الموبايل طويل أكتر من اللازم.")]
    public string MobileNumber { get; set; } = string.Empty;
}

public class CreatedDataEntryWorkerDto
{
    public Guid ProfileId { get; set; }
    public Guid UserId { get; set; }

    /// <summary>Shown once to the staff member who registered the worker (it's also emailed to the
    /// office's data-entry staff) — the worker signs in with NationalId + this password.</summary>
    public string InitialPassword { get; set; } = string.Empty;
}

public class DataEntryWorkerQueryDto
{
    public string? Search { get; set; }

    /// <summary>When set, each row says whether the worker can be applied to this ad.</summary>
    public Guid? JobAdvertisementId { get; set; }

    public int PageIndex { get; set; }
    public int PageSize { get; set; } = 20;
}

public class DataEntryWorkerListItemDto
{
    public Guid ProfileId { get; set; }
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;

    /// <summary>JobSeekerReviewStatus at this office.</summary>
    public string ReviewStatus { get; set; } = string.Empty;
    public bool IsEmployed { get; set; }

    public string? EnteredByName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? LastActivityByName { get; set; }
    public DateTime? LastActivityAt { get; set; }

    /// <summary>Only with JobAdvertisementId: null when the worker can be applied, otherwise why not
    /// (AlreadyApplied, NotApproved, Employed).</summary>
    public string? ApplyBlockedReason { get; set; }
}

public class DataEntryActivityDto
{
    public string Action { get; set; } = string.Empty;
    public string? ByName { get; set; }
    public DateTime At { get; set; }
}

public class DataEntryWorkerDto : DataEntryWorkerListItemDto
{
    public List<DataEntryActivityDto> Activities { get; set; } = [];
}

public class ApplyForWorkersDto
{
    [Required(ErrorMessage = "اختار الإعلان.")]
    public Guid JobAdvertisementId { get; set; }

    [MinLength(1, ErrorMessage = "اختار عامل واحد على الأقل.")]
    public List<Guid> WorkerIds { get; set; } = [];
}

public static class DataEntryApplyStatuses
{
    public const string Applied = "Applied";
    public const string AlreadyApplied = "AlreadyApplied";
    public const string NotApproved = "NotApproved";
    public const string Employed = "Employed";
    public const string NotFound = "NotFound";
    public const string Failed = "Failed";
}

public class ApplyForWorkerResultDto
{
    public Guid WorkerId { get; set; }
    public string FullName { get; set; } = string.Empty;

    /// <summary>DataEntryApplyStatuses.</summary>
    public string Status { get; set; } = string.Empty;
    public string? Message { get; set; }
}
