using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.Platform;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class JobTitleOptionConfiguration : IEntityTypeConfiguration<JobTitleOption>
{
    public void Configure(EntityTypeBuilder<JobTitleOption> b)
    {
        b.ToTable("JobTitleOptions");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);

        // Confirmed 2026-12-02: CategoryId now points at the pre-existing JobCategory table
        // (merged — JobTitleOption's own doc comment), not a separate JobTitleCategory.
        b.HasOne<JobCategory>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.CategoryId);
        b.HasIndex(x => new { x.CategoryId, x.Name }).IsUnique();
    }
}
