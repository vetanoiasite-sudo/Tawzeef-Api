namespace Tawzeef.Domain.Enums;

/// <summary>WORKFLOWS_AND_STATE_MACHINES.md §3 — the legal documents gating VerificationStatus ==
/// Approved. The first 3 are required from everyone; the rest depend on the business type
/// (2026-12-03) — see <see cref="EmployerRequiredDocuments"/>.</summary>
public enum EmployerDocumentType : byte
{
    CommercialRegister = 0,
    TaxCard = 1,
    OwnerNationalId = 2,
    PharmacyLicense = 3,
    ShopLeaseContract = 4,
    ShopLicense = 5,
}

/// <summary>The single source of truth for "which documents must this employer have" — every
/// submit / auto-approve / approve-profile check goes through <see cref="For"/>.</summary>
public static class EmployerRequiredDocuments
{
    private static readonly EmployerDocumentType[] Base =
    [
        EmployerDocumentType.CommercialRegister,
        EmployerDocumentType.TaxCard,
        EmployerDocumentType.OwnerNationalId,
    ];

    public static IReadOnlyList<EmployerDocumentType> For(EmployerBusinessType businessType) => businessType switch
    {
        EmployerBusinessType.Pharmacy => [.. Base, EmployerDocumentType.PharmacyLicense],
        EmployerBusinessType.Shop => [.. Base, EmployerDocumentType.ShopLeaseContract, EmployerDocumentType.ShopLicense],
        _ => Base,
    };

    public static string Label(EmployerDocumentType type) => type switch
    {
        EmployerDocumentType.CommercialRegister => "السجل التجاري",
        EmployerDocumentType.TaxCard => "البطاقة الضريبية",
        EmployerDocumentType.OwnerNationalId => "بطاقة الرقم القومي للمالك",
        EmployerDocumentType.PharmacyLicense => "رخصة الصيدلية",
        EmployerDocumentType.ShopLeaseContract => "عقد الإيجار",
        EmployerDocumentType.ShopLicense => "رخصة المحل",
        _ => type.ToString(),
    };
}
