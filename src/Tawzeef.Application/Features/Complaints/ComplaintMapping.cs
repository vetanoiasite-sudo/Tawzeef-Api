using Tawzeef.Domain.Entities.Complaints;

namespace Tawzeef.Application.Features.Complaints;

internal static class ComplaintMapping
{
    /// <summary>subjectName is resolved by the caller (a JobSeekerProfile.FullName or
    /// Employer.DisplayName lookup) — kept out of this pure mapper since it needs a DB round trip.</summary>
    /// <param name="senderName">Office-facing only (SenderNameResolver) — left null on the sender's own "my complaints" view.</param>
    public static ComplaintDto ToDto(this Complaint c, string subjectName, string? senderName = null) => new()
    {
        Id = c.Id,
        SenderType = c.SenderType.ToString(),
        SenderName = senderName,
        SubjectType = c.SubjectType.ToString(),
        SubjectId = c.SubjectId,
        SubjectName = subjectName,
        ComplaintText = c.ComplaintText,
        Status = c.Status.ToString(),
        ValidityDecision = c.ValidityDecision.ToString(),
        ResolutionNotes = c.ResolutionNotes,
        CreatedAt = c.CreationDate,
    };
}
