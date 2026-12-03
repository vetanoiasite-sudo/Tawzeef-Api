using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.CommercialAds;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class CommercialAdConfiguration : IEntityTypeConfiguration<CommercialAd>
{
    public void Configure(EntityTypeBuilder<CommercialAd> b)
    {
        b.ToTable("CommercialAds");
        b.Property(x => x.PackagePrice).HasColumnType("decimal(18,2)");
        b.Property(x => x.PackageCurrency).HasMaxLength(10);
        b.HasKey(x => x.Id);

        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.ImageStorageKey).IsRequired().HasMaxLength(500);
        b.Property(x => x.ImageOriginalFileName).IsRequired().HasMaxLength(260);
        b.Property(x => x.ImageContentType).IsRequired().HasMaxLength(100);
        b.Property(x => x.ClickThroughUrl).HasMaxLength(2000);
        b.Property(x => x.RejectionReason).HasMaxLength(500);

        // The hot path for public display (filtered by Status+ExpiresAt, then PlacementLevel in
        // memory/LINQ-to-entities — see CommercialAdService's public read method) and the expiry
        // background job's own read-time filter.
        b.HasIndex(x => new { x.Status, x.ExpiresAt });
        b.HasIndex(x => new { x.OfficeId, x.Status });
        b.HasIndex(x => new { x.AdvertiserId, x.Status });
    }
}
