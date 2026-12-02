using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.JobAdvertisements;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class JobAdvertisementLanguageRequirementConfiguration : IEntityTypeConfiguration<JobAdvertisementLanguageRequirement>
{
    public void Configure(EntityTypeBuilder<JobAdvertisementLanguageRequirement> b)
    {
        b.ToTable("JobAdvertisementLanguageRequirements");
        b.HasKey(x => x.Id);

        b.HasIndex(x => x.JobAdvertisementId);
        b.HasIndex(x => new { x.JobAdvertisementId, x.LanguageCode }).IsUnique();
    }
}
