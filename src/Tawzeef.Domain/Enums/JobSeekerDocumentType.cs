namespace Tawzeef.Domain.Enums;

/// <summary>DATABASE_DOCUMENTATION.md §4. NationalId/NationalIdBack are the front/back of the ID
/// card — confirmed 2026-12-02. See <see cref="JobSeekerRequiredDocuments"/> for which of these
/// are actually required.</summary>
public enum JobSeekerDocumentType : byte
{
    RecommendationLetter = 0,
    NationalId = 1,
    Cv = 2,
    NationalIdBack = 3,
}

/// <summary>Confirmed 2026-12-02: Cv is optional — useful extra info when a job seeker has one,
/// but never required to submit for review or to be approved, and never required to apply to a
/// job either (JobApplicationService.CreateAsync has no document checks of its own — it only
/// requires an Approved JobSeekerOfficeApplication). When present, a Cv is still reviewable like
/// any other document (JobSeekerReviewService.ApproveDocumentAsync/RejectDocumentAsync work on any
/// type); an employer only ever sees an Approved one (ApplicantReviewService.GetCvAsync).</summary>
public static class JobSeekerRequiredDocuments
{
    public static readonly JobSeekerDocumentType[] Types =
    [
        JobSeekerDocumentType.RecommendationLetter,
        JobSeekerDocumentType.NationalId,
        JobSeekerDocumentType.NationalIdBack,
    ];
}
