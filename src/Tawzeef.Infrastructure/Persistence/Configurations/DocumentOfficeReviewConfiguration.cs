using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.Offices;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class DocumentOfficeReviewConfiguration : IEntityTypeConfiguration<DocumentOfficeReview>
{
    public void Configure(EntityTypeBuilder<DocumentOfficeReview> b)
    {
        b.ToTable("DocumentOfficeReviews");
        b.HasKey(x => x.Id);
        b.Property(x => x.RejectionReason).HasMaxLength(500);

        // One decision per office per document — also the backstop against a double-click race.
        b.HasIndex(x => new { x.DocumentId, x.OfficeId }).IsUnique();
        b.HasIndex(x => x.OfficeId);
    }
}
