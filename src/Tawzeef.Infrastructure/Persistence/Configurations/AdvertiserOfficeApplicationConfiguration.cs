using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.Advertisers;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class AdvertiserOfficeApplicationConfiguration : IEntityTypeConfiguration<AdvertiserOfficeApplication>
{
    public void Configure(EntityTypeBuilder<AdvertiserOfficeApplication> b)
    {
        b.ToTable("AdvertiserOfficeApplications");
        b.HasKey(x => x.Id);

        b.Property(x => x.RejectionReason).HasMaxLength(500);

        // One application per advertiser per office — mirrors EmployerOfficeApplication's shape.
        b.HasIndex(x => new { x.AdvertiserId, x.OfficeId }).IsUnique();
        b.HasIndex(x => new { x.OfficeId, x.VerificationStatus });
    }
}
