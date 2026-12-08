namespace Tawzeef.Domain.Enums;

/// <summary>Which kind of ad a money movement belongs to — job ad (AdvertisementPayment) or
/// commercial ad (CommercialAdPayment).</summary>
public enum AdvertisementKind : byte
{
    Job = 0,
    Commercial = 1,
}
