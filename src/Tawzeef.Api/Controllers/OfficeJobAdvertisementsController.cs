using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Authorization;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.JobAdvertisements;
using Tawzeef.Application.Features.JobApplications;
using Tawzeef.Application.Features.Refunds;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Api.Controllers;

/// <summary>Office review queue + manual payment confirmation — API_DOCUMENTATION.md §3.6/§3.8's
/// /api/office/job-advertisements routes.</summary>
[Route("api/office/job-advertisements")]
public class OfficeJobAdvertisementsController(
    IJobAdvertisementReviewService service, IApplicantReviewService applicantReviewService, ICurrentUser currentUser, IPermissionChecker permissionChecker,
    IAdvertisementRefundService refundService) : ApiControllerBase
{
    [HttpGet]
    [RequiresPermission("jobadvertisements.review")]
    public async Task<IActionResult> ListQueue([FromQuery] JobAdvertisementQueryDto query, CancellationToken ct)
        => RespondPaged(await service.ListQueueAsync(RequireOfficeId(), query, ct));

    [HttpGet("{id:guid}")]
    [RequiresPermission("jobadvertisements.review")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Respond(await service.GetByIdAsync(RequireOfficeId(), id, ct,
            startReview: await permissionChecker.HasPermissionAsync(currentUser, "jobadvertisements.approve", ct)));

    /// <summary>Office-side correction — fixes a typo the employer themselves got wrong, no
    /// re-approval needed (IJobAdvertisementReviewService.UpdateAsync's doc comment).</summary>
    [HttpPut("{id:guid}")]
    [RequiresPermission("jobadvertisements.edit")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateJobAdvertisementDto dto, CancellationToken ct)
        => Respond(await service.UpdateAsync(RequireOfficeId(), id, dto, ct));

    /// <summary>Office correction of the employer's category/required job title from the fixed list
    /// (IJobAdvertisementReviewService.AssignCategoryAsync's doc comment).</summary>
    [HttpPost("{id:guid}/category")]
    [RequiresPermission("jobadvertisements.approve")]
    public async Task<IActionResult> AssignCategory(Guid id, [FromBody] AssignJobCategoryDto dto, CancellationToken ct)
        => Respond(await service.AssignCategoryAsync(RequireOfficeId(), id, dto, ct));

    [HttpPost("{id:guid}/approve")]
    [RequiresPermission("jobadvertisements.approve")]
    public async Task<IActionResult> Approve(Guid id, CancellationToken ct)
        => Respond(await service.ApproveAsync(RequireOfficeId(), RequireUserId(), id, ct));

    [HttpPost("{id:guid}/reject")]
    [RequiresPermission("jobadvertisements.reject")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JobAdvertisementReasonDto dto, CancellationToken ct)
        => Respond(await service.RejectAsync(RequireOfficeId(), RequireUserId(), id, dto.Reason, ct));

    [HttpPost("{id:guid}/pause")]
    [RequiresPermission("jobadvertisements.pause")]
    public async Task<IActionResult> Pause(Guid id, CancellationToken ct)
        => Respond(await service.PauseAsync(RequireOfficeId(), id, ct));

    [HttpPost("{id:guid}/resume")]
    [RequiresPermission("jobadvertisements.pause")]
    public async Task<IActionResult> Resume(Guid id, CancellationToken ct)
        => Respond(await service.ResumeAsync(RequireOfficeId(), id, ct));

    [HttpPost("{id:guid}/payment/confirm")]
    [RequiresPermission("advertisementpayments.record")]
    public async Task<IActionResult> ConfirmPayment(Guid id, [FromForm] ConfirmAdvertisementPaymentRequest request, CancellationToken ct)
    {
        if (request.File is null || request.File.Length == 0)
            return BadRequest(new { message = "صورة إيصال الدفع مطلوبة." });

        await using var stream = request.File.OpenReadStream();
        return Respond(await service.ConfirmPaymentAsync(
            RequireOfficeId(), RequireUserId(), id,
            stream, request.File.FileName, request.File.ContentType, request.File.Length, ct));
    }

    [HttpGet("{id:guid}/applicants")]
    [RequiresPermission("jobapplications.view")]
    public async Task<IActionResult> ListApplicants(Guid id, [FromQuery] JobApplicationQueryDto query, CancellationToken ct)
        => RespondPaged(await applicantReviewService.ListForOfficeAsync(RequireOfficeId(), id, query, ct));

    /// <summary>Refund all or part of this ad's payment with the transfer image; the ad closes
    /// (confirmed 2026-12-08).</summary>
    [HttpPost("{id:guid}/refund")]
    [RequiresPermission("jobadvertisements.refund")]
    public async Task<IActionResult> Refund(Guid id, [FromForm] RefundAdvertisementRequest request, CancellationToken ct)
    {
        if (request.File is null || request.File.Length == 0)
            return Respond(Tawzeef.Application.Common.ServiceResult.Invalid("صورة التحويل مطلوبة."));

        await using var stream = request.File.OpenReadStream();
        return Respond(await refundService.RefundJobAdAsync(
            RequireOfficeId(), RequireUserId(), id, new RefundInputDto { Mode = request.Mode, Value = request.Value },
            stream, request.File.FileName, request.File.ContentType, request.File.Length, ct));
    }

    [HttpGet("refunds/{refundId:guid}/receipt")]
    [RequiresPermission("jobadvertisements.review")]
    public async Task<IActionResult> GetRefundReceipt(Guid refundId, CancellationToken ct)
    {
        var result = await refundService.GetReceiptAsync(RequireOfficeId(), refundId, AdvertisementKind.Job, ct);
        if (!result.IsSuccess) return Respond(result);

        var file = result.Data!;
        return File(file.Content, string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType, file.FileName);
    }

    private Guid RequireUserId() => currentUser.Id ?? throw new UnauthorizedAccessException();
    private Guid RequireOfficeId() => currentUser.OfficeId ?? throw new UnauthorizedAccessException();
}
