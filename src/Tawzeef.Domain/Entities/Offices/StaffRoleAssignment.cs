using Tawzeef.Domain.Common;

namespace Tawzeef.Domain.Entities.Offices;

/// <summary>One role template (OfficeRoleTemplates code) held by an office staff member —
/// confirmed 2026-12-08: a person can hold several. The template's permissions are resolved from
/// code at check time (EffectivePermissions), so a template change applies to everyone holding it;
/// individual extras stay in StaffPermissionGrant.</summary>
public class StaffRoleAssignment : IEntity
{
    public Guid Id { get; set; }

    public Guid UserOfficeMembershipId { get; set; }
    public UserOfficeMembership? UserOfficeMembership { get; set; }

    public string TemplateCode { get; set; } = string.Empty;

    public Guid? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    public Guid? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
