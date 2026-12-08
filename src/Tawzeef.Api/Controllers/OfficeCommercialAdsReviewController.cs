using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Authorization;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.CommercialAds;
using Tawzeef.Application.Features.Refunds;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Api.Controllers;

/// <summary>Office review queue + manual payment confirmation — mirrors
/// OfficeJobAdvertisementsController, minus the category-assignment action this feature doesn't
/// have.</summary>
[Route("api/office/commercial-ads")]
public class OfficeCommercialAdsReviewController(ICommercialAdReviewService service, ICurrentUser currentUser, IPermissionChecker permissionChecker,
    IAdvertisementRefundService refundService) : ApiControllerBase
{
    [HttpGet]
    [RequiresPermission("commercialads.review")]
    public async Task<IActionResult> ListQueue([FromQuery] CommercialAdQueryDto query, CancellationToken ct)
        => RespondPaged(await service.ListQueueAsync(RequireOfficeId(), query, ct));

    [HttpGet("{id:guid}")]
    [RequiresPermission("commercialads.review")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Respond(await service.GetByIdAsync(RequireOfficeId(), id, ct,
            startReview: await permissionChecker.HasPermissionAsync(currentUser, "commercialads.approve", ct)));

    [HttpPost("{id:guid}/approve")]
    [RequiresPermission("commercialads.approve")]
    public async Task<IActionResult> Approve(Guid id, CancellationToken ct)
        => Respond(await service.ApproveAsync(RequireOfficeId(), RequireUserId(), id, ct));

    [HttpPost("{id:guid}/reject")]
    [RequiresPermission("commercialads.reject")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] CommercialAdReasonDto dto, CancellationToken ct)
        => Respond(await service.RejectAsync(RequireOfficeId(), RequireUserId(), id, dto.Reason, ct));

    [HttpPost("{id:guid}/pause")]
    [RequiresPermission("commercialads.pause")]
    public async Task<IActionResult> Pause(Guid id, CancellationToken ct)
        => Respond(await service.PauseAsync(RequireOfficeId(), id, ct));

    [HttpPost("{id:guid}/resume")]
    [RequiresPermission("commercialads.pause")]
    public async Task<IActionResult> Resume(Guid id, CancellationToken ct)
        => Respond(await service.ResumeAsync(RequireOfficeId(), id, ct));

    [HttpPost("{id:guid}/payment/confirm")]
    [RequiresPermission("advertisementpayments.record")]
    public async Task<IActionResult> ConfirmPayment(Guid id, [FromForm] ConfirmCommercialAdPaymentRequest request, CancellationToken ct)
    {
        if (request.File is null || request.File.Length == 0)
            return BadRequest(new { message = "صورة إيصال الدفع مطلوبة." });

        await using var stream = request.File.OpenReadStream();
        return Respond(await service.ConfirmPaymentAsync(
            RequireOfficeId(), RequireUserId(), id,
            stream, request.File.FileName, request.File.ContentType, request.File.Length, ct));
    }

    [HttpGet("payments/{paymentId:guid}/receipt")]
    [RequiresPermission("commercialads.review")]
    public async Task<IActionResult> GetReceipt(Guid paymentId, CancellationToken ct)
    {
        var result = await service.GetReceiptAsync(RequireOfficeId(), paymentId, ct);
        if (!result.IsSuccess) return Respond(result);

        var file = result.Data!;
        return File(file.Content, string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType, file.FileName);
    }

    /// <summary>This office's ad image in any status — the public image link only serves Published
    /// ads (audit 🟡 2026-12-03).</summary>
    [HttpGet("{id:guid}/image")]
    [RequiresPermission("commercialads.review")]
    public async Task<IActionResult> GetImage(Guid id, CancellationToken ct)
    {
        var image = await service.GetImageAsync(RequireOfficeId(), id, ct);
        if (image is null) return NotFound();
        return File(image.Content, image.ContentType);
    }

    /// <summary>Refund all or part of this ad's payment with the transfer image; the ad closes
    /// (confirmed 2026-12-08).</summary>
    [HttpPost("{id:guid}/refund")]
    [RequiresPermission("commercialads.refund")]
    public async Task<IActionResult> Refund(Guid id, [FromForm] RefundAdvertisementRequest request, CancellationToken ct)
    {
        if (request.File is null || request.File.Length == 0)
            return Respond(Tawzeef.Application.Common.ServiceResult.Invalid("صورة التحويل مطلوبة."));

        await using var stream = request.File.OpenReadStream();
        return Respond(await refundService.RefundCommercialAdAsync(
            RequireOfficeId(), RequireUserId(), id, new RefundInputDto { Mode = request.Mode, Value = request.Value },
            stream, request.File.FileName, request.File.ContentType, request.File.Length, ct));
    }

    [HttpGet("refunds/{refundId:guid}/receipt")]
    [RequiresPermission("commercialads.review")]
    public async Task<IActionResult> GetRefundReceipt(Guid refundId, CancellationToken ct)
    {
        var result = await refundService.GetReceiptAsync(RequireOfficeId(), refundId, AdvertisementKind.Commercial, ct);
        if (!result.IsSuccess) return Respond(result);

        var file = result.Data!;
        return File(file.Content, string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType, file.FileName);
    }

    private Guid RequireUserId() => currentUser.Id ?? throw new UnauthorizedAccessException();
    private Guid RequireOfficeId() => currentUser.OfficeId ?? throw new UnauthorizedAccessException();
}
