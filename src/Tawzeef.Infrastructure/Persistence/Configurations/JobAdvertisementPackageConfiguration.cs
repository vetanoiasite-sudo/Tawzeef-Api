using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.JobAdvertisements;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class JobAdvertisementPackageConfiguration : IEntityTypeConfiguration<JobAdvertisementPackage>
{
    public void Configure(EntityTypeBuilder<JobAdvertisementPackage> b)
    {
        b.ToTable("JobAdvertisementPackages");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).IsRequired().HasMaxLength(100);
        b.Property(x => x.Currency).IsRequired().HasMaxLength(3);
        b.Property(x => x.Price).HasColumnType("decimal(18,2)");

        b.HasIndex(x => new { x.OfficeId, x.IsActive, x.Level });
    }
}
