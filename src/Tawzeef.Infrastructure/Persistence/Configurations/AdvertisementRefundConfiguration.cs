using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.JobAdvertisements;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class AdvertisementRefundConfiguration : IEntityTypeConfiguration<AdvertisementRefund>
{
    public void Configure(EntityTypeBuilder<AdvertisementRefund> b)
    {
        b.ToTable("AdvertisementRefunds");
        b.HasKey(x => x.Id);

        b.Property(x => x.Amount).HasPrecision(18, 2);
        b.Property(x => x.Percent).HasPrecision(5, 2);
        b.Property(x => x.Currency).IsRequired().HasMaxLength(3);
        b.Property(x => x.ReceiptStorageKey).IsRequired().HasMaxLength(100);
        b.Property(x => x.ReceiptOriginalFileName).IsRequired().HasMaxLength(255);
        b.Property(x => x.ReceiptContentType).IsRequired().HasMaxLength(100);

        // One refund per payment — the DB-level backstop against a double refund.
        b.HasIndex(x => new { x.Kind, x.PaymentId }).IsUnique();
        b.HasIndex(x => new { x.OfficeId, x.RefundedAt });
        b.HasIndex(x => new { x.Kind, x.AdvertisementId });
    }
}
