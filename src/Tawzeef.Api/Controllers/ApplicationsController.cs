using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Authorization;
using Tawzeef.Api.Common;
using Tawzeef.Application.Common;
using Tawzeef.Application.Features.EmployerStaff;
using Tawzeef.Application.Features.Interviews;
using Tawzeef.Domain.Contracts;

namespace Tawzeef.Api.Controllers;

/// <summary>API_DOCUMENTATION.md §3.9's shared /api/applications/{id}/... routes — scoped per
/// caller (Employer own ad / Office own office / JobSeeker own application) in the service layer,
/// never by the controller's route prefix, since the same endpoints serve all three actors.</summary>
[Route("api/applications")]
public class ApplicationsController(
    IInterviewService interviewService,
    IHiringFollowUpService hiringFollowUpService,
    IApplicantEvaluationService evaluationService,
    IEmployerStaffService staff,
    ICurrentUser currentUser) : ApiControllerBase
{
    [HttpPost("{id:guid}/interview")]
    [RequiresPermission("interviews.schedule")]
    public async Task<IActionResult> ScheduleInterview(Guid id, [FromBody] CreateInterviewDto dto, CancellationToken ct)
        => await Logged(await interviewService.ScheduleAsync(RequireUserId(), id, dto, ct), id, "حدد مقابلة", ct);

    [HttpPut("{id:guid}/interview")]
    [RequiresPermission("interviews.edit")]
    public async Task<IActionResult> UpdateInterview(Guid id, [FromBody] UpdateInterviewDto dto, CancellationToken ct)
        => await Logged(await interviewService.UpdateAsync(RequireUserId(), id, dto, ct), id, "عدّل المقابلة", ct);

    [HttpGet("{id:guid}/interview")]
    [RequiresPermission("interviews.view")]
    public async Task<IActionResult> GetInterview(Guid id, CancellationToken ct)
        => Respond(await interviewService.GetAsync(RequireUserId(), currentUser.OfficeId, id, ct));

    [HttpPost("{id:guid}/interview-report")]
    [RequiresPermission("interviewreports.create")]
    public async Task<IActionResult> CreateInterviewReport(Guid id, [FromBody] CreateInterviewReportDto dto, CancellationToken ct)
        => await Logged(await interviewService.CreateReportAsync(RequireUserId(), id, dto, ct), id, "كتب تقرير المقابلة", ct);

    [HttpGet("{id:guid}/interview-report")]
    [RequiresPermission("interviewreports.view")]
    public async Task<IActionResult> GetInterviewReport(Guid id, CancellationToken ct)
        => Respond(await interviewService.GetReportAsync(RequireUserId(), currentUser.OfficeId, id, ct));

    [HttpPost("{id:guid}/hiring-follow-up")]
    [RequiresPermission("hiringfollowupreports.create")]
    public async Task<IActionResult> CreateHiringFollowUp(Guid id, [FromBody] CreateHiringFollowUpDto dto, CancellationToken ct)
        => Respond(await hiringFollowUpService.CreateAsync(RequireOfficeId(), RequireUserId(), id, dto, ct));

    [HttpPut("{id:guid}/hiring-follow-up")]
    [RequiresPermission("hiringfollowupreports.create")]
    public async Task<IActionResult> CompleteHiringFollowUp(Guid id, [FromBody] CompleteHiringFollowUpDto dto, CancellationToken ct)
        => Respond(await hiringFollowUpService.CompleteAsync(RequireOfficeId(), RequireUserId(), id, dto, ct));

    [HttpGet("{id:guid}/hiring-follow-up")]
    [RequiresPermission("hiringfollowupreports.view")]
    public async Task<IActionResult> GetHiringFollowUp(Guid id, CancellationToken ct)
        => Respond(await hiringFollowUpService.GetAsync(RequireUserId(), currentUser.OfficeId, id, ct));

    [HttpPost("{id:guid}/evaluation")]
    [RequiresPermission("applicantevaluationreports.create")]
    public async Task<IActionResult> CreateEvaluation(Guid id, [FromBody] CreateApplicantEvaluationDto dto, CancellationToken ct)
        => await Logged(await evaluationService.CreateOrReplaceAsync(RequireUserId(), id, dto, ct), id, "قيّم المتقدم", ct);

    [HttpGet("{id:guid}/evaluation")]
    [RequiresPermission("applicantevaluationreports.view")]
    public async Task<IActionResult> GetEvaluation(Guid id, CancellationToken ct)
        => Respond(await evaluationService.GetAsync(RequireUserId(), currentUser.OfficeId, id, ct));

    /// <summary>Records "who did what" for the company when a company account acted (2026-12-08);
    /// office/job-seeker callers are ignored by the log itself.</summary>
    private async Task<IActionResult> Logged(ServiceResult result, Guid applicationId, string verb, CancellationToken ct)
    {
        if (result.IsSuccess && currentUser.OfficeId is null) await staff.LogApplicationAsync(RequireUserId(), applicationId, verb, ct);
        return Respond(result);
    }

    private Guid RequireUserId() => currentUser.Id ?? throw new UnauthorizedAccessException();
    private Guid RequireOfficeId() => currentUser.OfficeId ?? throw new UnauthorizedAccessException();
}
