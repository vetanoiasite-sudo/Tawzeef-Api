using Microsoft.Extensions.Configuration;
using Tawzeef.Application.Common;
using Tawzeef.Application.Features.OfficeUsers;
using Tawzeef.Domain.Common;
using Tawzeef.Domain.Entities.Offices;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.OfficeUsers;

/// <summary>Confirmed 2026-12-08: office roles are fixed templates (several per person) + extra
/// permissions; مدير الخدمة holds everything; مسئول الصلاحيات manages staff only.</summary>
public class OfficeRoleTemplatesTests
{
    [Fact]
    public void EffectivePermissions_UnionOfTemplatesAndExtras_NeverAdminOnlyCodes()
    {
        var codes = EffectivePermissions.Compute(OfficeRole.OfficeStaff,
            [OfficeRoleTemplates.Accountant, OfficeRoleTemplates.DataEntry], ["complaints.view", "complaints.decide"]);

        Assert.Contains("advertisementpayments.record", codes);
        Assert.Contains("dataentry.apply", codes);
        Assert.Contains("complaints.view", codes);
        Assert.Contains("dashboards.view", codes); // universal
        Assert.DoesNotContain("complaints.decide", codes); // OfficeAdmin-only, even as a grant
        Assert.DoesNotContain("jobadvertisements.approve", codes);
    }

    [Fact]
    public void EffectivePermissions_FatherTemplate_IsReadOnly()
    {
        var codes = EffectivePermissions.Compute(OfficeRole.OfficeStaff, [OfficeRoleTemplates.Father], []);
        var writeVerbs = new[] { ".approve", ".reject", ".edit", ".invite", ".deactivate", ".record", ".refund", ".manage", ".pause", ".suspend", ".reinstate", ".create", ".triage", ".resolve", ".apply" };
        Assert.DoesNotContain(codes, c => writeVerbs.Any(c.EndsWith) && !c.StartsWith("officeuserprofile."));
        Assert.Contains("jobseekers.viewdocuments", codes);
        Assert.Contains("advertisementpayments.view", codes);
    }

    [Fact]
    public void EffectivePermissions_OfficeAdmin_HoldsEverything()
    {
        var codes = EffectivePermissions.Compute(OfficeRole.OfficeAdmin, [], []);
        Assert.Equal(PermissionCatalogue.All.Count, codes.Count);
    }

    [Fact]
    public void EveryTemplatePermission_IsGrantable()
    {
        var grantable = PermissionCatalogue.StaffGrantable.Select(p => p.Code).ToHashSet();
        foreach (var template in OfficeRoleTemplates.All)
            Assert.All(template.PermissionCodes, code => Assert.Contains(code, grantable));
    }

    private sealed record Setup(
        AppDbContext Context, OfficeUserService Service, RecordingEmailSender Email, Guid OfficeId,
        UserOfficeMembership Admin, UserOfficeMembership Manager, UserOfficeMembership Father,
        UserOfficeMembership OtherManager, UserOfficeMembership Staff);

    private static async Task<Setup> ArrangeAsync()
    {
        var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var office = new EmploymentOffice { Id = Guid.NewGuid(), Name = "مكتب", Code = "X", Status = OfficeStatus.Active };
        context.EmploymentOffices.Add(office);

        UserOfficeMembership Member(string name, OfficeRole role, params string[] templates)
        {
            var user = TestIdentity.AddUser(context, name, $"{Guid.NewGuid():N}@example.com");
            var m = new UserOfficeMembership { Id = Guid.NewGuid(), UserId = user.Id, OfficeId = office.Id, Role = role, MembershipStatus = MembershipStatus.Active };
            context.UserOfficeMemberships.Add(m);
            foreach (var t in templates)
                context.StaffRoleAssignments.Add(new StaffRoleAssignment { Id = Guid.NewGuid(), UserOfficeMembershipId = m.Id, TemplateCode = t });
            return m;
        }

        var admin = Member("مدير", OfficeRole.OfficeAdmin);
        var manager = Member("مسئول صلاحيات", OfficeRole.OfficeStaff, OfficeRoleTemplates.PermissionsManager);
        var father = Member("أبونا", OfficeRole.OfficeStaff, OfficeRoleTemplates.Father);
        var otherManager = Member("مسئول صلاحيات تاني", OfficeRole.OfficeStaff, OfficeRoleTemplates.PermissionsManager);
        var staff = Member("موظف", OfficeRole.OfficeStaff, OfficeRoleTemplates.DataEntry);
        await context.SaveChangesAsync();

        var email = new RecordingEmailSender();
        var service = new OfficeUserService(uow, TestIdentity.UserManager(context), email, new ConfigurationBuilder().Build());
        return new Setup(context, service, email, office.Id, admin, manager, father, otherManager, staff);
    }

    [Fact]
    public async Task PermissionsManager_ChangesStaffRoles()
    {
        var s = await ArrangeAsync();

        var result = await s.Service.UpdatePermissionsAsync(s.OfficeId, s.Manager.UserId, s.Staff.Id,
            new UpdateOfficeUserPermissionsDto { TemplateCodes = [OfficeRoleTemplates.Accountant], PermissionCodes = ["complaints.view"] });

        Assert.True(result.IsSuccess);
        Assert.Equal([OfficeRoleTemplates.Accountant], s.Context.StaffRoleAssignments.Where(a => a.UserOfficeMembershipId == s.Staff.Id).Select(a => a.TemplateCode).ToList());
        Assert.Equal(["complaints.view"], s.Context.StaffPermissionGrants.Where(g => g.UserOfficeMembershipId == s.Staff.Id).Select(g => g.PermissionCode).ToList());
        Assert.Contains("advertisementpayments.record", result.Data!.EffectivePermissionCodes);
    }

    [Theory]
    [InlineData("self")]
    [InlineData("admin")]
    [InlineData("father")]
    [InlineData("otherManager")]
    public async Task PermissionsManager_CannotTouchProtectedMembers(string who)
    {
        var s = await ArrangeAsync();
        var target = who switch { "self" => s.Manager, "admin" => s.Admin, "father" => s.Father, _ => s.OtherManager };

        var update = await s.Service.UpdatePermissionsAsync(s.OfficeId, s.Manager.UserId, target.Id,
            new UpdateOfficeUserPermissionsDto { TemplateCodes = [OfficeRoleTemplates.Accountant] });
        Assert.Equal(ResultError.Forbidden, update.Error);

        var deactivate = await s.Service.DeactivateAsync(s.OfficeId, s.Manager.UserId, target.Id);
        Assert.False(deactivate.IsSuccess);
    }

    [Fact]
    public async Task PermissionsManager_CannotHandOutManagerOnlyRolesOrUserManagement()
    {
        var s = await ArrangeAsync();

        var asManager = await s.Service.UpdatePermissionsAsync(s.OfficeId, s.Manager.UserId, s.Staff.Id,
            new UpdateOfficeUserPermissionsDto { TemplateCodes = [OfficeRoleTemplates.PermissionsManager] });
        Assert.Equal(ResultError.Validation, asManager.Error);

        var asFather = await s.Service.UpdatePermissionsAsync(s.OfficeId, s.Manager.UserId, s.Staff.Id,
            new UpdateOfficeUserPermissionsDto { TemplateCodes = [OfficeRoleTemplates.Father] });
        Assert.Equal(ResultError.Validation, asFather.Error);

        var extra = await s.Service.UpdatePermissionsAsync(s.OfficeId, s.Manager.UserId, s.Staff.Id,
            new UpdateOfficeUserPermissionsDto { PermissionCodes = ["officeusers.invite"] });
        Assert.Equal(ResultError.Validation, extra.Error);

        var invitesAdmin = await s.Service.InviteAsync(s.Manager.UserId, false, s.OfficeId,
            new InviteOfficeStaffDto { FullName = "x", Email = "new@example.com", Role = OfficeRole.OfficeAdmin });
        Assert.Equal(ResultError.Forbidden, invitesAdmin.Error);

        // مدير الخدمة can do all of it.
        var byAdmin = await s.Service.UpdatePermissionsAsync(s.OfficeId, s.Admin.UserId, s.Staff.Id,
            new UpdateOfficeUserPermissionsDto { TemplateCodes = [OfficeRoleTemplates.PermissionsManager] });
        Assert.True(byAdmin.IsSuccess);
    }

    [Fact]
    public async Task Invite_StoresTemplates_AndRejectsOldRoles()
    {
        var s = await ArrangeAsync();

        var ok = await s.Service.InviteAsync(s.Manager.UserId, false, s.OfficeId, new InviteOfficeStaffDto
        {
            FullName = "محاسب", Email = "acc@example.com", Role = OfficeRole.OfficeStaff,
            TemplateCodes = [OfficeRoleTemplates.Accountant, OfficeRoleTemplates.AccountsAuditor],
        });
        Assert.True(ok.IsSuccess);
        var invite = s.Context.OfficeStaffInvites.Single(i => i.Email == "acc@example.com");
        Assert.Equal("Accountant,AccountsAuditor", invite.TemplateCodesCsv);
        Assert.Contains("المحاسب + مراجع الحسابات", s.Email.Sent.Single().Body);

        var oldRole = await s.Service.InviteAsync(s.Admin.UserId, false, s.OfficeId, new InviteOfficeStaffDto
        {
            FullName = "x", Email = "old@example.com", Role = OfficeRole.Viewer,
        });
        Assert.Equal(ResultError.Validation, oldRole.Error);
    }

    [Fact]
    public async Task List_TellsTheManagerWhoTheyMayManage()
    {
        var s = await ArrangeAsync();

        var list = (await s.Service.ListAsync(s.OfficeId, s.Manager.UserId)).Data!;

        Assert.False(list.Single(u => u.MembershipId == s.Admin.Id).CanManage);
        Assert.False(list.Single(u => u.MembershipId == s.Father.Id).CanManage);
        Assert.False(list.Single(u => u.MembershipId == s.Manager.Id).CanManage);
        Assert.True(list.Single(u => u.MembershipId == s.Staff.Id).CanManage);
    }
}
