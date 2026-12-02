using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.CommercialAds;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class CommercialAdPaymentConfiguration : IEntityTypeConfiguration<CommercialAdPayment>
{
    public void Configure(EntityTypeBuilder<CommercialAdPayment> b)
    {
        b.ToTable("CommercialAdPayments");
        b.HasKey(x => x.Id);

        b.Property(x => x.Amount).HasColumnType("decimal(18,2)");
        b.Property(x => x.Currency).IsRequired().HasMaxLength(3);
        b.Property(x => x.PaymentMethod).IsRequired().HasMaxLength(50);
        b.Property(x => x.TransactionReference).HasMaxLength(200);
        b.Property(x => x.ReceiptOriginalFileName).HasMaxLength(260);
        b.Property(x => x.ReceiptContentType).HasMaxLength(100);

        b.HasIndex(x => new { x.CommercialAdId, x.PaymentStatus });

        // At most one payment ever, per ad — same reasoning/pattern as
        // AdvertisementPaymentConfiguration's own unique index: the DB-level backstop for
        // CommercialAdReviewService.ConfirmPaymentAsync's race under concurrent requests.
        b.HasIndex(x => x.CommercialAdId).IsUnique();
    }
}
