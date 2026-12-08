using System.ComponentModel.DataAnnotations;

namespace Tawzeef.Application.Features.Refunds;

public enum RefundMode
{
    /// <summary>The whole payment.</summary>
    Full = 0,

    /// <summary>Part of it, entered as an amount.</summary>
    Amount = 1,

    /// <summary>Part of it, entered as a percentage of the payment.</summary>
    Percent = 2,
}

/// <summary>The refund form (confirmed 2026-12-08): all of the payment, or part of it as an amount
/// or a percentage — the transfer image comes as the multipart file next to these fields.</summary>
public class RefundInputDto
{
    [Required(ErrorMessage = "اختار نوع الاسترداد.")]
    public RefundMode Mode { get; set; }

    /// <summary>The amount (Mode = Amount) or the percentage (Mode = Percent); ignored for Full.</summary>
    public decimal? Value { get; set; }
}

public class RefundDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal? Percent { get; set; }
    public DateTime RefundedAt { get; set; }
    public string? RefundedByName { get; set; }

    /// <summary>Authenticated API path to the transfer image (same pattern as payment receipts).</summary>
    public string ReceiptUrl { get; set; } = string.Empty;
}

public class RefundReceiptFileDto
{
    public Stream Content { get; set; } = Stream.Null;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
}
