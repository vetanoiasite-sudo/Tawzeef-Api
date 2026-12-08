using Tawzeef.Application.Common;
using Tawzeef.Application.Features.JobSeekers;
using Tawzeef.Domain.Entities.JobSeekers;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.DataEntry;

/// <summary>Confirmed 2026-12-08: the staff member who registered a worker can't approve that
/// worker — neither the profile nor a document (approving the last document approves the profile).</summary>
public class OwnWorkerApprovalTests
{
    [Fact]
    public async Task Registrar_CannotApproveDocumentsOrProfile_AnotherReviewerCan()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var officeId = Guid.NewGuid();
        var registrar = Guid.NewGuid();
        var otherReviewer = Guid.NewGuid();
        var profile = new JobSeekerProfile
        {
            Id = Guid.NewGuid(), UserId = Guid.NewGuid(), FullName = "عامل", NationalId = "28801011234599", MobileNumber = "010",
            EnteredByOfficeId = officeId, EnteredByUserId = registrar,
        };
        var document = new JobSeekerDocument { Id = Guid.NewGuid(), JobSeekerId = profile.Id, DocumentType = JobSeekerDocumentType.NationalId };
        context.JobSeekerProfiles.Add(profile);
        context.JobSeekerDocuments.Add(document);
        context.JobSeekerOfficeApplications.Add(new JobSeekerOfficeApplication
        {
            Id = Guid.NewGuid(), JobSeekerId = profile.Id, OfficeId = officeId, ReviewStatus = JobSeekerReviewStatus.UnderReview,
        });
        await context.SaveChangesAsync();
        var service = new JobSeekerReviewService(uow, new FakeFileStorage(), new FakeNotificationService());

        Assert.Equal(ResultError.Forbidden, (await service.ApproveDocumentAsync(officeId, registrar, profile.Id, document.Id)).Error);
        Assert.Equal(ResultError.Forbidden, (await service.ApproveProfileAsync(officeId, registrar, profile.Id)).Error);

        Assert.True((await service.ApproveDocumentAsync(officeId, otherReviewer, profile.Id, document.Id)).IsSuccess);
    }
}
