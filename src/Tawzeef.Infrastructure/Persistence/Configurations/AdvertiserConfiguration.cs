using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.Advertisers;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class AdvertiserConfiguration : IEntityTypeConfiguration<Advertiser>
{
    public void Configure(EntityTypeBuilder<Advertiser> b)
    {
        b.ToTable("Advertisers");
        b.HasKey(x => x.Id);

        b.Property(x => x.DisplayName).IsRequired().HasMaxLength(250);
        b.Property(x => x.RepresentativeName).HasMaxLength(200);
        b.Property(x => x.CompanyPhone).HasMaxLength(30);
        b.Property(x => x.CompanyEmail).HasMaxLength(200);
        b.Property(x => x.LogoStorageKey).HasMaxLength(500);
        b.Property(x => x.LogoOriginalFileName).HasMaxLength(260);
        b.Property(x => x.LogoContentType).HasMaxLength(100);

        b.HasIndex(x => x.UserId).IsUnique();
    }
}
