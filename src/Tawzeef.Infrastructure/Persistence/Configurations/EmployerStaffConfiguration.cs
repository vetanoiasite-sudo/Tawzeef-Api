using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.Employers;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class EmployerMemberConfiguration : IEntityTypeConfiguration<EmployerMember>
{
    public void Configure(EntityTypeBuilder<EmployerMember> b)
    {
        b.ToTable("EmployerMembers");
        b.HasKey(x => x.Id);
        b.HasIndex(x => x.UserId).IsUnique();
        b.HasIndex(x => new { x.EmployerId, x.Status });
    }
}

public class EmployerStaffInviteConfiguration : IEntityTypeConfiguration<EmployerStaffInvite>
{
    public void Configure(EntityTypeBuilder<EmployerStaffInvite> b)
    {
        b.ToTable("EmployerStaffInvites");
        b.HasKey(x => x.Id);
        b.Property(x => x.Email).IsRequired().HasMaxLength(200);
        b.Property(x => x.FullName).IsRequired().HasMaxLength(200);
        b.Property(x => x.InviteToken).IsRequired().HasMaxLength(100);
        b.HasIndex(x => x.InviteToken).IsUnique();
        b.HasIndex(x => x.Email);
        b.HasIndex(x => x.EmployerId);
    }
}

public class EmployerActivityConfiguration : IEntityTypeConfiguration<EmployerActivity>
{
    public void Configure(EntityTypeBuilder<EmployerActivity> b)
    {
        b.ToTable("EmployerActivities");
        b.HasKey(x => x.Id);
        b.Property(x => x.Action).IsRequired().HasMaxLength(300);
        b.Property(x => x.RelatedType).HasMaxLength(60);
        b.HasIndex(x => new { x.EmployerId, x.At });
        b.HasIndex(x => new { x.RelatedType, x.RelatedId });
    }
}
