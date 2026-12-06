using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Tawzeef.Application.Common;
using Tawzeef.Domain.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.Offices;
using Tawzeef.Domain.Enums;
using Tawzeef.Domain.Identity;

namespace Tawzeef.Application.Features.OfficeUsers;

public class OfficeUserService(
    IUnitOfWork uow, UserManager<ApplicationUser> userManager, IEmailSender emailSender, IConfiguration configuration)
    : IOfficeUserService
{
    private const int InviteValidDays = 7;

    private static readonly Dictionary<OfficeRole, string> RoleArabicLabels = new()
    {
        [OfficeRole.OfficeAdmin] = "مدير مكتب",
        [OfficeRole.OfficeStaff] = "موظف مكتب",
        [OfficeRole.Viewer] = "مشاهد",
        [OfficeRole.FinanceAccounts] = "حسابات مالية",
        [OfficeRole.RecruitmentOfficer] = "مسؤول توظيف",
    };

    public async Task<ServiceResult> InviteAsync(
        Guid inviterId, bool inviterIsSuperAdmin, Guid? inviterOfficeId, InviteOfficeStaffDto dto, CancellationToken ct = default,
        string? requestOrigin = null)
    {
        Guid officeId;
        if (inviterIsSuperAdmin)
        {
            if (dto.OfficeId is null) return ServiceResult.Invalid("لازم تحدد المكتب لما تبعت دعوة كسوبر أدمن.");
            officeId = dto.OfficeId.Value;
        }
        else
        {
            // An OfficeAdmin can only ever invite into their own office — RBAC_PERMISSIONS.md
            // footnote 1 (never escalate by targeting another office).
            officeId = inviterOfficeId!.Value;
        }

        var office = await uow.Repository<EmploymentOffice>().FindAsync(o => o.Id == officeId && o.Status == OfficeStatus.Active, ct: ct);
        if (office is null) return ServiceResult.Invalid("اختار مكتب فعّال وصالح.");

        var email = dto.Email.Trim();
        if (await userManager.FindByEmailAsync(email) is not null)
            return ServiceResult.Conflict("البريد الإلكتروني ده متسجل بحساب تاني بالفعل.");

        // Only an invite that can still be accepted blocks a new one (2026-12-03) — an expired one
        // used to block that email forever, while the accept page told the invitee to ask for a new invite.
        var now = DateTime.UtcNow;
        var hasPendingInvite = await uow.Repository<OfficeStaffInvite>().AnyAsync(
            i => i.Email == email && i.AcceptedAt == null && i.ExpiresAt > now, ct);
        if (hasPendingInvite) return ServiceResult.Conflict("فيه دعوة متبعتة للبريد الإلكتروني ده لسه مستنية الرد.");

        if (dto.Role.IsFullAccess() && dto.PermissionCodes.Count > 0)
            return ServiceResult.Invalid("الدور ده بياخد كل الصلاحيات أوتوماتيك — متبعتش صلاحيات إضافية معاه.");

        if (!dto.Role.IsFullAccess())
        {
            var invalid = ValidatePermissionCodes(dto.PermissionCodes);
            if (invalid is not null) return ServiceResult.Invalid(invalid);
        }

        var invite = new OfficeStaffInvite
        {
            Id = Guid.NewGuid(),
            OfficeId = officeId,
            Email = email,
            FullName = dto.FullName.Trim(),
            Role = dto.Role,
            PermissionCodesCsv = string.Join(',', dto.PermissionCodes.Distinct()),
            InvitedBy = inviterId,
            InviteToken = RandomNumberGenerator.GetHexString(48),
            ExpiresAt = DateTime.UtcNow.AddDays(InviteValidDays),
        };
        await uow.Repository<OfficeStaffInvite>().AddAsync(invite, ct);
        await uow.SaveChangesAsync(ct);

        // 2026-12-06: the live invite email carried a link with no domain ("/accept-invite?...") — the
        // setting was empty on the server. The configured URL wins; otherwise the site the inviting
        // admin is using (the request's own origin), so the link always opens.
        var configured = (configuration["App:FrontendBaseUrl"] ?? string.Empty).Trim();
        var frontendBaseUrl = (string.IsNullOrEmpty(configured) ? requestOrigin ?? string.Empty : configured).TrimEnd('/');
        var acceptLink = $"{frontendBaseUrl}/accept-invite?token={invite.InviteToken}";
        var roleLabel = RoleArabicLabels.GetValueOrDefault(dto.Role, dto.Role.ToString());
        var officeName = office.ArName ?? office.Name;
        await emailSender.SendAsync(
            email,
            "تمت دعوتك للانضمام إلى توظيف",
            $"تم دعوتك كـ \"{roleLabel}\" في \"{officeName}\" على منصة توظيف.\n\n" +
            $"لإكمال حسابك وتحديد كلمة المرور الخاصة بك، افتح الرابط التالي:\n{acceptLink}\n\n" +
            $"هذا الرابط صالح لمدة {InviteValidDays} أيام.",
            ct);

        return ServiceResult.Success();
    }

    public async Task<ServiceResult<IReadOnlyList<OfficeUserDto>>> ListAsync(Guid officeId, CancellationToken ct = default)
    {
        var memberships = await uow.Repository<UserOfficeMembership>().ListAsync(m => m.OfficeId == officeId, ct: ct);
        var membershipIds = memberships.Select(m => m.Id).ToList();

        var grants = membershipIds.Count == 0
            ? []
            : await uow.Repository<StaffPermissionGrant>().ListAsync(g => membershipIds.Contains(g.UserOfficeMembershipId), ct: ct);
        var grantsByMembership = grants.GroupBy(g => g.UserOfficeMembershipId).ToDictionary(g => g.Key, g => g.Select(x => x.PermissionCode).ToList());

        var result = new List<OfficeUserDto>();
        foreach (var m in memberships)
        {
            var user = await userManager.FindByIdAsync(m.UserId.ToString());
            result.Add(new OfficeUserDto
            {
                MembershipId = m.Id,
                UserId = m.UserId,
                FullName = user?.FullName ?? string.Empty,
                MobileNumber = user?.PhoneNumber ?? string.Empty,
                Role = m.Role.ToString(),
                MembershipStatus = m.MembershipStatus.ToString(),
                PermissionCodes = grantsByMembership.GetValueOrDefault(m.Id, []),
            });
        }

        return ServiceResult<IReadOnlyList<OfficeUserDto>>.Success(result);
    }

    public async Task<ServiceResult<OfficeUserDto>> UpdatePermissionsAsync(
        Guid officeId, Guid membershipId, List<string> permissionCodes, CancellationToken ct = default)
    {
        var membership = await uow.Repository<UserOfficeMembership>().FindAsync(m => m.Id == membershipId && m.OfficeId == officeId, ct: ct);
        if (membership is null) return ServiceResult<OfficeUserDto>.NotFound("المستخدم ده مش موجود في المكتب.");
        if (membership.Role.IsFullAccess())
            return ServiceResult<OfficeUserDto>.Invalid("الدور ده بياخد كل الصلاحيات أوتوماتيك بالفعل — مفيش حاجة تتعدّل.");

        var invalid = ValidatePermissionCodes(permissionCodes);
        if (invalid is not null) return ServiceResult<OfficeUserDto>.Invalid(invalid);

        var existing = await uow.Repository<StaffPermissionGrant>().ListAsync(g => g.UserOfficeMembershipId == membershipId, ct: ct);
        foreach (var g in existing) uow.Repository<StaffPermissionGrant>().Delete(g);

        var distinctCodes = permissionCodes.Distinct().ToList();
        foreach (var code in distinctCodes)
        {
            await uow.Repository<StaffPermissionGrant>().AddAsync(new StaffPermissionGrant
            {
                Id = Guid.NewGuid(),
                UserOfficeMembershipId = membershipId,
                PermissionCode = code,
            }, ct);
        }

        await uow.SaveChangesAsync(ct);

        var user = await userManager.FindByIdAsync(membership.UserId.ToString());
        return ServiceResult<OfficeUserDto>.Success(new OfficeUserDto
        {
            MembershipId = membership.Id,
            UserId = membership.UserId,
            FullName = user?.FullName ?? string.Empty,
            MobileNumber = user?.PhoneNumber ?? string.Empty,
            Role = membership.Role.ToString(),
            MembershipStatus = membership.MembershipStatus.ToString(),
            PermissionCodes = distinctCodes,
        });
    }

    public async Task<ServiceResult> DeactivateAsync(Guid officeId, Guid actingUserId, Guid membershipId, CancellationToken ct = default)
    {
        var membership = await uow.Repository<UserOfficeMembership>().FindAsync(m => m.Id == membershipId && m.OfficeId == officeId, ct: ct);
        if (membership is null) return ServiceResult.NotFound("المستخدم ده مش موجود في المكتب.");

        if (membership.UserId == actingUserId)
            return ServiceResult.Invalid("مينفعش تلغي صلاحيتك إنت نفسك.");

        if (membership.Role == OfficeRole.OfficeAdmin)
        {
            var otherActiveAdmins = await uow.Repository<UserOfficeMembership>().CountAsync(
                m => m.OfficeId == officeId && m.Role == OfficeRole.OfficeAdmin
                    && m.MembershipStatus == MembershipStatus.Active && m.Id != membershipId,
                ct);
            if (otherActiveAdmins == 0)
                return ServiceResult.Invalid("ده آخر مدير في المكتب — ادعي مدير تاني قبل ما تلغي صلاحية ده.");
        }

        membership.MembershipStatus = MembershipStatus.Revoked;
        uow.Repository<UserOfficeMembership>().Update(membership);

        var user = await userManager.FindByIdAsync(membership.UserId.ToString());
        if (user is not null)
        {
            user.AccountStatus = AccountStatus.Deactivated;
            await userManager.UpdateAsync(user);
        }

        await uow.SaveChangesAsync(ct);
        return ServiceResult.Success();
    }

    private static string? ValidatePermissionCodes(List<string> permissionCodes)
    {
        var validCodes = PermissionCatalogue.All.Select(p => p.Code).ToHashSet();
        var unknown = permissionCodes.Where(c => !validCodes.Contains(c)).ToList();
        if (unknown.Count > 0) return $"Unknown permission code(s): {string.Join(", ", unknown)}.";

        var adminOnly = permissionCodes.Where(c => PermissionCatalogue.OfficeAdminOnly.Contains(c)).ToList();
        if (adminOnly.Count > 0) return $"These permissions are OfficeAdmin-only and can't be granted: {string.Join(", ", adminOnly)}.";

        return null;
    }
}
