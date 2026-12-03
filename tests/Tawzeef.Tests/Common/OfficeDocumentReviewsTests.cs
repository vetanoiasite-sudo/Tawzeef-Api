using Tawzeef.Application.Common;
using Tawzeef.Domain.Entities.Offices;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Common;

/// <summary>Confirmed 2026-12-03 (product owner): each office reviews shared documents separately.</summary>
public class OfficeDocumentReviewsTests
{
    [Fact]
    public async Task OneOfficeRejecting_DoesNotChangeAnotherOfficesApproval()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var documentId = Guid.NewGuid();
        var officeA = Guid.NewGuid();
        var officeB = Guid.NewGuid();

        await OfficeDocumentReviews.RecordAsync(uow, documentId, officeA, DocumentReviewStatus.Approved, null, Guid.NewGuid(), default);
        await uow.SaveChangesAsync();
        var summary = await OfficeDocumentReviews.RecordAsync(uow, documentId, officeB, DocumentReviewStatus.Rejected, "صورة مش واضحة", Guid.NewGuid(), default);
        await uow.SaveChangesAsync();

        var a = await OfficeDocumentReviews.ForOfficeAsync(uow, officeA, [documentId], default);
        var b = await OfficeDocumentReviews.ForOfficeAsync(uow, officeB, [documentId], default);
        Assert.Equal(DocumentReviewStatus.Approved, OfficeDocumentReviews.StatusIn(a, documentId));
        Assert.Equal(DocumentReviewStatus.Rejected, OfficeDocumentReviews.StatusIn(b, documentId));
        // Owner-facing summary: a rejection anywhere is shown to the owner, with its reason.
        Assert.Equal((DocumentReviewStatus.Rejected, "صورة مش واضحة"), summary);
    }

    [Fact]
    public async Task ReReviewBySameOffice_UpdatesItsOwnRow_AndUnreviewedOfficeIsPending()
    {
        await using var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var documentId = Guid.NewGuid();
        var office = Guid.NewGuid();

        await OfficeDocumentReviews.RecordAsync(uow, documentId, office, DocumentReviewStatus.Rejected, "x", Guid.NewGuid(), default);
        await uow.SaveChangesAsync();
        var summary = await OfficeDocumentReviews.RecordAsync(uow, documentId, office, DocumentReviewStatus.Approved, null, Guid.NewGuid(), default);
        await uow.SaveChangesAsync();

        Assert.Equal((DocumentReviewStatus.Approved, (string?)null), summary);
        Assert.Single(await uow.Repository<DocumentOfficeReview>().ListAsync(r => r.DocumentId == documentId));
        var other = await OfficeDocumentReviews.ForOfficeAsync(uow, Guid.NewGuid(), [documentId], default);
        Assert.Equal(DocumentReviewStatus.Pending, OfficeDocumentReviews.StatusIn(other, documentId));
    }
}
