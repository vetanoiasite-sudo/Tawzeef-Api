using Tawzeef.Application.Common;
using Tawzeef.Application.Features.DataEntry;
using Tawzeef.Application.Features.JobApplications;
using Tawzeef.Application.Features.Notifications;
using Tawzeef.Application.Features.PublicJobs;
using Tawzeef.Domain.Common;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.JobSeekers;
using Tawzeef.Domain.Entities.Offices;
using Tawzeef.Domain.Enums;
using Tawzeef.Infrastructure.Persistence;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Features.DataEntry;

/// <summary>Confirmed 2026-12-08: office data entry registers workers (no email; national-ID login),
/// gets their notifications, and applies to jobs for several workers at once.</summary>
public class DataEntryServiceTests
{
    private sealed record Setup(
        AppDbContext Context, DataEntryService Service, NotificationService Notifications, RecordingEmailSender Email,
        Guid OfficeId, Guid ClerkId, Guid OtherClerkId, Guid AccountantId);

    private static async Task<Setup> ArrangeAsync()
    {
        var context = InMemoryDbContextFactory.Create();
        var uow = new UnitOfWork(context);
        var office = new EmploymentOffice { Id = Guid.NewGuid(), Name = "مكتب", Code = "X", Status = OfficeStatus.Active };
        context.EmploymentOffices.Add(office);

        Guid Member(string name, string email, params string[] templates)
        {
            var user = TestIdentity.AddUser(context, name, email);
            var m = new UserOfficeMembership { Id = Guid.NewGuid(), UserId = user.Id, OfficeId = office.Id, Role = OfficeRole.OfficeStaff, MembershipStatus = MembershipStatus.Active };
            context.UserOfficeMemberships.Add(m);
            foreach (var t in templates)
                context.StaffRoleAssignments.Add(new StaffRoleAssignment { Id = Guid.NewGuid(), UserOfficeMembershipId = m.Id, TemplateCode = t });
            return user.Id;
        }

        var clerk = Member("موظف داتا 1", "clerk1@example.com", OfficeRoleTemplates.DataEntry);
        var otherClerk = Member("موظف داتا 2", "clerk2@example.com", OfficeRoleTemplates.DataEntry);
        var accountant = Member("محاسب", "acc@example.com", OfficeRoleTemplates.Accountant);
        // مدير الخدمة holds dataentry.* too, but worker mail is for the data-entry staff only.
        var admin = TestIdentity.AddUser(context, "مدير الخدمة", "admin@example.com");
        context.UserOfficeMemberships.Add(new UserOfficeMembership { Id = Guid.NewGuid(), UserId = admin.Id, OfficeId = office.Id, Role = OfficeRole.OfficeAdmin, MembershipStatus = MembershipStatus.Active });
        await context.SaveChangesAsync();

        var email = new RecordingEmailSender();
        var userManager = TestIdentity.UserManager(context);
        var notifications = new NotificationService(uow, userManager, email);
        var service = new DataEntryService(uow, userManager, email, notifications,
            new PublicJobSearchService(uow), new JobApplicationService(uow, notifications));
        return new Setup(context, service, notifications, email, office.Id, clerk, otherClerk, accountant);
    }

    private static CreateDataEntryWorkerDto Worker(string nationalId, string mobile) =>
        new() { FullName = "عامل " + nationalId[^2..], NationalId = nationalId, MobileNumber = mobile };

    [Fact]
    public async Task CreateWorker_NoEmail_LinkedToOffice_CredentialsEmailedToDataEntryOnly()
    {
        var s = await ArrangeAsync();

        var result = await s.Service.CreateWorkerAsync(s.OfficeId, s.ClerkId, Worker("29001011234567", "01000000001"));

        Assert.True(result.IsSuccess);
        var profile = s.Context.JobSeekerProfiles.Single();
        Assert.Equal((s.OfficeId, s.ClerkId), (profile.EnteredByOfficeId!.Value, profile.EnteredByUserId!.Value));
        Assert.Null(profile.Email);
        var user = s.Context.Users.Single(u => u.Id == profile.UserId);
        Assert.Null(user.Email);
        Assert.NotNull(user.AcceptedTermsAt);
        Assert.Equal(JobSeekerReviewStatus.Draft, s.Context.JobSeekerOfficeApplications.Single(a => a.JobSeekerId == profile.Id && a.OfficeId == s.OfficeId).ReviewStatus);
        Assert.Equal("سجّل العامل", s.Context.DataEntryActivities.Single().Action);

        var recipients = s.Email.Sent.Select(e => e.To).OrderBy(x => x).ToList();
        Assert.Equal(["clerk1@example.com", "clerk2@example.com"], recipients); // not the accountant
        Assert.All(s.Email.Sent, e => Assert.Contains(result.Data!.InitialPassword, e.Body));
        Assert.True(await TestIdentity.UserManager(s.Context).CheckPasswordAsync(user, result.Data!.InitialPassword));
    }

    [Fact]
    public async Task CreateWorker_DuplicateNationalIdOrMobile_Rejected()
    {
        var s = await ArrangeAsync();
        await s.Service.CreateWorkerAsync(s.OfficeId, s.ClerkId, Worker("29001011234567", "01000000001"));

        Assert.Equal(ResultError.Conflict, (await s.Service.CreateWorkerAsync(s.OfficeId, s.ClerkId, Worker("29001011234567", "01000000002"))).Error);
        Assert.Equal(ResultError.Conflict, (await s.Service.CreateWorkerAsync(s.OfficeId, s.ClerkId, Worker("29001011234568", "01000000001"))).Error);
    }

    [Fact]
    public async Task WorkerNotification_IsCopiedToDataEntryStaff()
    {
        var s = await ArrangeAsync();
        var created = (await s.Service.CreateWorkerAsync(s.OfficeId, s.ClerkId, Worker("29001011234567", "01000000001"))).Data!;
        s.Email.Sent.Clear();

        await s.Notifications.CreateAsync(s.OfficeId, created.UserId, "Interview.Scheduled", "عندك مقابلة بكرة.");
        await s.Context.SaveChangesAsync();

        var rows = s.Context.Notifications.ToList();
        Assert.Contains(rows, n => n.RecipientUserId == created.UserId && n.EventType == "Interview.Scheduled");
        var copies = rows.Where(n => n.EventType == "DataEntry.Interview.Scheduled").ToList();
        Assert.Equal(new[] { s.ClerkId, s.OtherClerkId }.OrderBy(x => x), copies.Select(n => n.RecipientUserId).OrderBy(x => x));
        Assert.All(copies, n => Assert.StartsWith("[العامل: عامل 67]", n.Message));
        Assert.Equal(2, s.Email.Sent.Count);
        Assert.DoesNotContain(rows, n => n.RecipientUserId == s.AccountantId);
    }

    [Fact]
    public async Task Apply_ForSeveralWorkers_EachGetsItsOwnResult()
    {
        var s = await ArrangeAsync();
        var approved = (await s.Service.CreateWorkerAsync(s.OfficeId, s.ClerkId, Worker("29001011234561", "01000000001"))).Data!;
        var draft = (await s.Service.CreateWorkerAsync(s.OfficeId, s.ClerkId, Worker("29001011234562", "01000000002"))).Data!;
        var app = s.Context.JobSeekerOfficeApplications.Single(a => a.JobSeekerId == approved.ProfileId);
        app.ReviewStatus = JobSeekerReviewStatus.Approved;
        var ad = new JobAdvertisement { Id = Guid.NewGuid(), OfficeId = s.OfficeId, EmployerId = Guid.NewGuid(), Title = "عامل مخزن", Status = JobAdvertisementStatus.Published, PublishedAt = DateTime.UtcNow };
        s.Context.JobAdvertisements.Add(ad);
        await s.Context.SaveChangesAsync();

        var results = (await s.Service.ApplyAsync(s.OfficeId, s.OtherClerkId,
            new ApplyForWorkersDto { JobAdvertisementId = ad.Id, WorkerIds = [approved.ProfileId, draft.ProfileId, Guid.NewGuid()] })).Data!;

        Assert.Equal(DataEntryApplyStatuses.Applied, results[0].Status);
        Assert.Equal(DataEntryApplyStatuses.NotApproved, results[1].Status);
        Assert.Equal(DataEntryApplyStatuses.NotFound, results[2].Status);
        var application = s.Context.JobApplications.Single();
        Assert.Equal((approved.ProfileId, s.OtherClerkId), (application.JobSeekerId, application.AppliedByUserId!.Value));

        var again = (await s.Service.ApplyAsync(s.OfficeId, s.ClerkId,
            new ApplyForWorkersDto { JobAdvertisementId = ad.Id, WorkerIds = [approved.ProfileId] })).Data!;
        Assert.Equal(DataEntryApplyStatuses.AlreadyApplied, again[0].Status);

        var picker = (await s.Service.ListWorkersAsync(s.OfficeId, new DataEntryWorkerQueryDto { JobAdvertisementId = ad.Id })).Data!.Items;
        Assert.Equal(DataEntryApplyStatuses.AlreadyApplied, picker.Single(w => w.ProfileId == approved.ProfileId).ApplyBlockedReason);
        Assert.Equal(DataEntryApplyStatuses.NotApproved, picker.Single(w => w.ProfileId == draft.ProfileId).ApplyBlockedReason);
    }

    [Fact]
    public async Task OtherOfficesWorkers_AreInvisible()
    {
        var s = await ArrangeAsync();
        var created = (await s.Service.CreateWorkerAsync(s.OfficeId, s.ClerkId, Worker("29001011234567", "01000000001"))).Data!;

        Assert.Equal(ResultError.NotFound, (await s.Service.ResolveWorkerUserIdAsync(Guid.NewGuid(), created.ProfileId)).Error);
        Assert.Empty((await s.Service.ListWorkersAsync(Guid.NewGuid(), new DataEntryWorkerQueryDto())).Data!.Items);
    }
}
