using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.JobSeekers;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class JobSeekerLanguageConfiguration : IEntityTypeConfiguration<JobSeekerLanguage>
{
    public void Configure(EntityTypeBuilder<JobSeekerLanguage> b)
    {
        b.ToTable("JobSeekerLanguages");
        b.HasKey(x => x.Id);

        b.Property(x => x.LanguageName).IsRequired().HasMaxLength(100);

        b.HasIndex(x => x.JobSeekerId);
    }
}
