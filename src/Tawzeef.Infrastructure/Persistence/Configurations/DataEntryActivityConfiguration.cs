using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.JobSeekers;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class DataEntryActivityConfiguration : IEntityTypeConfiguration<DataEntryActivity>
{
    public void Configure(EntityTypeBuilder<DataEntryActivity> b)
    {
        b.ToTable("DataEntryActivities");
        b.HasKey(x => x.Id);

        b.Property(x => x.Action).IsRequired().HasMaxLength(200);
        b.HasIndex(x => new { x.JobSeekerId, x.At });
        b.HasIndex(x => new { x.OfficeId, x.At });
    }
}
