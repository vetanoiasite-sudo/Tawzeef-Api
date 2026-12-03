namespace Tawzeef.Domain.Enums;

/// <summary>Confirmed 2026-12-03 (product owner): only pharmacies and shops need extra documents;
/// everything else (company, factory, ...) is Other. See <see cref="EmployerRequiredDocuments"/>.</summary>
public enum EmployerBusinessType : byte
{
    Other = 0,
    Pharmacy = 1,
    Shop = 2,
}
