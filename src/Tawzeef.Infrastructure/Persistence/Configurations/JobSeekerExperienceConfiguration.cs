using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.JobSeekers;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class JobSeekerExperienceConfiguration : IEntityTypeConfiguration<JobSeekerExperience>
{
    public void Configure(EntityTypeBuilder<JobSeekerExperience> b)
    {
        b.ToTable("JobSeekerExperiences");
        b.HasKey(x => x.Id);

        b.Property(x => x.CompanyName).IsRequired().HasMaxLength(200);
        b.Property(x => x.JobTitle).IsRequired().HasMaxLength(200);
        b.Property(x => x.Responsibilities).HasMaxLength(2000);

        b.HasIndex(x => x.JobSeekerId);
    }
}
