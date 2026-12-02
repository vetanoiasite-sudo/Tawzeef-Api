using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.Platform;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class JobTitleCategoryConfiguration : IEntityTypeConfiguration<JobTitleCategory>
{
    public void Configure(EntityTypeBuilder<JobTitleCategory> b)
    {
        b.ToTable("JobTitleCategories");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).IsRequired().HasMaxLength(100);

        b.HasIndex(x => x.Name).IsUnique();
    }
}
