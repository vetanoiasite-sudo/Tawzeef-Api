using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.JobSeekers;

namespace Tawzeef.Application.Features.JobSeekers;

/// <summary>Confirmed 2026-12-03 (full-project audit): the single definition of "this job seeker is
/// currently employed", and the only two places that change it.
///
/// "Currently employed" = EmployedAt set and no LeftJobAt (a new job clears LeftJobAt). Before this:
/// an office-recorded hire (HiringFollowUpService) never set EmployedAt at all, so the hired seeker
/// kept applying, kept getting "still searching?" check-ins and was missing from the office's
/// employed list; and a seeker who LEFT a job kept EmployedAt forever, so they never got job-match
/// notifications or check-ins again and couldn't report a new job (409). Employment is a fact about
/// the person, so it is applied to every one of their office applications, not just one office's
/// row (other offices kept sending check-ins/match notifications to an employed seeker).</summary>
public static class EmploymentStatus
{
    // EF queries spell the same rule inline: (a.EmployedAt == null || a.LeftJobAt != null) = not employed.
    public static bool IsCurrentlyEmployed(JobSeekerOfficeApplication a) => a.EmployedAt != null && a.LeftJobAt == null;

    public static async Task MarkEmployedAsync(IUnitOfWork uow, Guid jobSeekerId, DateTime employedAt, CancellationToken ct)
    {
        var applications = await uow.Repository<JobSeekerOfficeApplication>().ListAsync(a => a.JobSeekerId == jobSeekerId, ct: ct);
        foreach (var application in applications)
        {
            application.EmployedAt = employedAt;
            application.LeftJobAt = null;
            application.LeftJobNotes = null;
            application.NextEmploymentCheckDueAt = null;
            uow.Repository<JobSeekerOfficeApplication>().Update(application);
        }
    }

    public static async Task MarkLeftJobAsync(IUnitOfWork uow, Guid jobSeekerId, DateTime leftAt, string? notes, CancellationToken ct)
    {
        var applications = await uow.Repository<JobSeekerOfficeApplication>().ListAsync(
            a => a.JobSeekerId == jobSeekerId && a.EmployedAt != null && a.LeftJobAt == null, ct: ct);
        foreach (var application in applications)
        {
            application.LeftJobAt = leftAt;
            application.LeftJobNotes = notes;
            // Back to searching — the monthly "still searching?" check-in resumes.
            application.NextEmploymentCheckDueAt = leftAt.AddMonths(1);
            uow.Repository<JobSeekerOfficeApplication>().Update(application);
        }
    }
}
