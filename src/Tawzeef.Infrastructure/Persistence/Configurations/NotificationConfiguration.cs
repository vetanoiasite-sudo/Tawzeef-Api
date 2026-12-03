using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.Notifications;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> b)
    {
        b.ToTable("Notifications");
        b.HasKey(x => x.Id);

        b.Property(x => x.EventType).IsRequired().HasMaxLength(80);
        b.Property(x => x.RelatedType).HasMaxLength(60);
        // Widened 1000 → 4000 (2026-12-03): messages embed office-written text allowed up to 2000
        // chars (resolution notes, suggestion replies, suspension reasons) — at 1000 a long note
        // made the whole action fail with a truncation error. NotificationService also caps it.
        b.Property(x => x.Message).IsRequired().HasMaxLength(Notification.MessageMaxLength);

        // DATABASE_DOCUMENTATION.md §7: the exact index the unread-count query runs against.
        b.HasIndex(x => new { x.RecipientUserId, x.ReadAt });
    }
}
