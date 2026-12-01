namespace Tawzeef.Domain.Enums;

public enum AdvertiserVerificationStatus : byte
{
    Draft = 0,
    Submitted = 1,
    UnderReview = 2,
    Approved = 3,
    Rejected = 4,
}
