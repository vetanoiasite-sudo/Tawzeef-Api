using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawzeef.Domain.Entities.Offices;

namespace Tawzeef.Infrastructure.Persistence.Configurations;

public class StaffRoleAssignmentConfiguration : IEntityTypeConfiguration<StaffRoleAssignment>
{
    public void Configure(EntityTypeBuilder<StaffRoleAssignment> b)
    {
        b.ToTable("StaffRoleAssignments");
        b.HasKey(x => x.Id);

        b.Property(x => x.TemplateCode).IsRequired().HasMaxLength(60);
        b.HasIndex(x => new { x.UserOfficeMembershipId, x.TemplateCode }).IsUnique();

        b.HasOne(x => x.UserOfficeMembership).WithMany(m => m.RoleAssignments)
            .HasForeignKey(x => x.UserOfficeMembershipId).OnDelete(DeleteBehavior.Cascade);
    }
}
