using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.JobAdvertisements;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class JobAdvertisementConfiguration : IEntityTypeConfiguration<JobAdvertisement>
{
    public void Configure(EntityTypeBuilder<JobAdvertisement> b)
    {
        b.ToTable("JobAdvertisements");
        b.HasKey(x => x.Id);

        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Description).HasMaxLength(4000);
        b.Property(x => x.Address).HasMaxLength(300);
        b.Property(x => x.City).HasMaxLength(100);
        b.Property(x => x.RequiredJobTitle).HasMaxLength(200);
        b.Property(x => x.SalaryMin).HasColumnType("decimal(18,2)");

        // Job terms (2026-12-03).
        b.Property(x => x.WorkShiftsJson).HasMaxLength(1000);
        b.Property(x => x.Commissions).HasMaxLength(300);
        b.Property(x => x.AnnualRaise).HasMaxLength(300);
        b.Property(x => x.Allowances).HasMaxLength(300);
        b.Property(x => x.OtherDetails).HasMaxLength(2000);
        b.Property(x => x.ComputerSkillsNote).HasMaxLength(300);
        b.Property(x => x.LanguagesNote).HasMaxLength(300);
        b.Property(x => x.ResidenceGovernorate).HasMaxLength(100);
        b.Property(x => x.ResidenceArea).HasMaxLength(100);
        b.Property(x => x.PackagePrice).HasColumnType("decimal(18,2)");
        b.Property(x => x.PackageCurrency).HasMaxLength(10);
        b.Property(x => x.RejectionReason).HasMaxLength(500);

        // DATABASE_DOCUMENTATION.md §5 — the hot path for public search and the expiry read-time filter.
        b.HasIndex(x => new { x.OfficeId, x.Status, x.ExpiresAt });
        b.HasIndex(x => new { x.EmployerId, x.Status });

        // No navigation property on JobAdvertisement — resolved via an explicit query in service
        // code, same unconstrained-reference style already used for RenewedFromAdvertisementId
        // above (no HasOne/WithMany, just an indexed Guid column).
        b.HasIndex(x => x.CategoryId);
        b.HasIndex(x => new { x.Status, x.PendingApplicantsLastNotifiedAt });
        b.HasIndex(x => new { x.Status, x.ExpiryReminderSentAt, x.ExpiresAt });
    }
}
