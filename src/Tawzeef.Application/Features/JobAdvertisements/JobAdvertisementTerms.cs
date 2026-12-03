using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json;
using Tawzeef.Domain.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.Platform;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.JobAdvertisements;

/// <summary>Confirmed 2026-12-03 (product owner): the job-ad terms added on top of the structured
/// requirements. The matched ones (experience, age, gender, social status, near-residence) feed
/// JobMatchCalculator; everything else is display-only. Posted by the employer's form and the
/// office's edit form alike.</summary>
public class JobAdTermsInputDto
{
    public ExperienceRange? RequiredExperience { get; set; }

    [Range(15, 80, ErrorMessage = "السن لازم يكون بين 15 و80.")]
    public byte? RequiredAgeMin { get; set; }

    [Range(15, 80, ErrorMessage = "السن لازم يكون بين 15 و80.")]
    public byte? RequiredAgeMax { get; set; }

    /// <summary>Null = "الاتنين".</summary>
    public Gender? RequiredGender { get; set; }
    public SocialStatus? RequiredSocialStatus { get; set; }

    public bool RequireNearResidence { get; set; }

    [MaxLength(100, ErrorMessage = "اسم المحافظة طويل أكتر من اللازم.")]
    public string? ResidenceGovernorate { get; set; }

    [MaxLength(100, ErrorMessage = "اسم المنطقة طويل أكتر من اللازم.")]
    public string? ResidenceArea { get; set; }

    [MaxLength(300, ErrorMessage = "تفاصيل الكمبيوتر طويلة أكتر من اللازم.")]
    public string? ComputerSkillsNote { get; set; }

    [MaxLength(300, ErrorMessage = "تفاصيل اللغة طويلة أكتر من اللازم.")]
    public string? LanguagesNote { get; set; }

    public bool StudentsAllowed { get; set; }

    [MaxLength(4, ErrorMessage = "مواعيد العمل أكتر من اللازم.")]
    public List<WorkShiftInputDto> WorkShifts { get; set; } = [];

    [MaxLength(300, ErrorMessage = "العمولات والحوافز طويلة أكتر من اللازم.")]
    public string? Commissions { get; set; }
    public bool SocialInsurance { get; set; }
    public bool HealthInsurance { get; set; }

    [MaxLength(300, ErrorMessage = "الزيادة السنوية طويلة أكتر من اللازم.")]
    public string? AnnualRaise { get; set; }

    [MaxLength(300, ErrorMessage = "البدلات طويلة أكتر من اللازم.")]
    public string? Allowances { get; set; }
    public bool TransportProvided { get; set; }
    public bool AccommodationProvided { get; set; }

    [MaxLength(7, ErrorMessage = "أيام الإجازة أكتر من اللازم.")]
    public List<DayOfWeek> WeeklyOffDays { get; set; } = [];

    [MaxLength(2000, ErrorMessage = "النص طويل أكتر من اللازم.")]
    public string? OtherDetails { get; set; }
}

public class WorkShiftInputDto
{
    public WorkShift Shift { get; set; }

    /// <summary>"HH:mm", optional.</summary>
    [MaxLength(5)]
    public string? From { get; set; }

    [MaxLength(5)]
    public string? To { get; set; }
}

public class WorkShiftDto
{
    public string Shift { get; set; } = string.Empty;
    public string? From { get; set; }
    public string? To { get; set; }
}

public class JobAdTermsDto
{
    public string? RequiredExperience { get; set; }
    public int? RequiredAgeMin { get; set; }
    public int? RequiredAgeMax { get; set; }
    public string? RequiredGender { get; set; }
    public string? RequiredSocialStatus { get; set; }
    public bool RequireNearResidence { get; set; }
    public string? ResidenceGovernorate { get; set; }
    public string? ResidenceArea { get; set; }
    public string? ComputerSkillsNote { get; set; }
    public string? LanguagesNote { get; set; }
    public bool StudentsAllowed { get; set; }
    public List<WorkShiftDto> WorkShifts { get; set; } = [];
    public string? Commissions { get; set; }
    public bool SocialInsurance { get; set; }
    public bool HealthInsurance { get; set; }
    public string? AnnualRaise { get; set; }
    public string? Allowances { get; set; }
    public bool TransportProvided { get; set; }
    public bool AccommodationProvided { get; set; }
    public List<string> WeeklyOffDays { get; set; } = [];
    public string? OtherDetails { get; set; }
}

internal static class JobAdvertisementTerms
{
    private sealed record StoredShift(string Shift, string? From, string? To);

    public static async Task<string?> ValidateAsync(IUnitOfWork uow, JobAdTermsInputDto? terms, CancellationToken ct)
    {
        if (terms is null) return null;

        if (terms.RequiredExperience is { } exp && !Enum.IsDefined(exp)) return "الخبرة المطلوبة مش صحيحة.";
        if (terms.RequiredGender is { } g && !Enum.IsDefined(g)) return "الجنس المطلوب مش صحيح.";
        if (terms.RequiredSocialStatus is { } s && !Enum.IsDefined(s)) return "الحالة الاجتماعية مش صحيحة.";
        if (terms.RequiredAgeMin is { } min && terms.RequiredAgeMax is { } max && min > max)
            return "السن \"من\" لازم يكون أقل من أو يساوي \"إلى\".";

        if (terms.WorkShifts.Any(w => !Enum.IsDefined(w.Shift))) return "ميعاد العمل مش صحيح.";
        if (terms.WorkShifts.Select(w => w.Shift).Distinct().Count() != terms.WorkShifts.Count)
            return "متكررش نفس الميعاد أكتر من مرة.";
        foreach (var w in terms.WorkShifts)
        {
            if (!IsTimeOrEmpty(w.From) || !IsTimeOrEmpty(w.To)) return "اكتب الوقت بالشكل 09:00.";
        }

        if (terms.WeeklyOffDays.Any(d => !Enum.IsDefined(d))) return "يوم الإجازة مش صحيح.";
        if (terms.WeeklyOffDays.Distinct().Count() != terms.WeeklyOffDays.Count) return "متكررش نفس اليوم.";

        if (terms.RequireNearResidence)
        {
            if (string.IsNullOrWhiteSpace(terms.ResidenceGovernorate)) return "اختار محافظة السكن المطلوبة.";
            var governorateName = terms.ResidenceGovernorate.Trim();
            var governorate = await uow.Repository<Governorate>().FindAsync(x => x.Name == governorateName && x.IsActive, ct: ct);
            if (governorate is null) return "المحافظة دي مش موجودة.";
            if (!string.IsNullOrWhiteSpace(terms.ResidenceArea))
            {
                var areaName = terms.ResidenceArea.Trim();
                if (!await uow.Repository<City>().AnyAsync(c => c.GovernorateId == governorate.Id && c.Name == areaName && c.IsActive, ct))
                    return "المنطقة دي مش تابعة للمحافظة المختارة.";
            }
        }

        return null;
    }

    private static bool IsTimeOrEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) || TimeOnly.TryParseExact(value.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>Call only after <see cref="ValidateAsync"/>. A null input clears nothing (older
    /// clients that don't send terms keep the ad's current terms).</summary>
    public static void Apply(JobAdvertisement ad, JobAdTermsInputDto? terms)
    {
        if (terms is null) return;

        ad.RequiredExperience = terms.RequiredExperience == ExperienceRange.NoExperience ? null : terms.RequiredExperience;
        ad.RequiredAgeMin = terms.RequiredAgeMin;
        ad.RequiredAgeMax = terms.RequiredAgeMax;
        ad.RequiredGender = terms.RequiredGender;
        ad.RequiredSocialStatus = terms.RequiredSocialStatus;
        ad.RequireNearResidence = terms.RequireNearResidence;
        ad.ResidenceGovernorate = terms.RequireNearResidence ? Clean(terms.ResidenceGovernorate) : null;
        ad.ResidenceArea = terms.RequireNearResidence ? Clean(terms.ResidenceArea) : null;
        ad.ComputerSkillsNote = ad.RequiredComputerSkills ? Clean(terms.ComputerSkillsNote) : null;
        ad.LanguagesNote = Clean(terms.LanguagesNote);
        ad.StudentsAllowed = terms.StudentsAllowed;
        ad.WorkShiftsJson = terms.WorkShifts.Count == 0
            ? null
            : JsonSerializer.Serialize(terms.WorkShifts
                .OrderBy(w => w.Shift)
                .Select(w => new StoredShift(w.Shift.ToString(), Clean(w.From), Clean(w.To))));
        ad.Commissions = Clean(terms.Commissions);
        ad.SocialInsurance = terms.SocialInsurance;
        ad.HealthInsurance = terms.HealthInsurance;
        ad.AnnualRaise = Clean(terms.AnnualRaise);
        ad.Allowances = Clean(terms.Allowances);
        ad.TransportProvided = terms.TransportProvided;
        ad.AccommodationProvided = terms.AccommodationProvided;
        ad.WeeklyOffDays = terms.WeeklyOffDays.Aggregate(0, (mask, day) => mask | (1 << (int)day));
        ad.OtherDetails = Clean(terms.OtherDetails);
    }

    public static List<WorkShiftDto> Shifts(JobAdvertisement ad)
    {
        if (string.IsNullOrWhiteSpace(ad.WorkShiftsJson)) return [];
        try
        {
            return (JsonSerializer.Deserialize<List<StoredShift>>(ad.WorkShiftsJson) ?? [])
                .Select(s => new WorkShiftDto { Shift = s.Shift, From = s.From, To = s.To })
                .ToList();
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public static List<string> OffDays(JobAdvertisement ad) =>
        Enum.GetValues<DayOfWeek>().Where(d => (ad.WeeklyOffDays & (1 << (int)d)) != 0).Select(d => d.ToString()).ToList();

    public static JobAdTermsDto ToDto(JobAdvertisement ad) => new()
    {
        RequiredExperience = ad.RequiredExperience?.ToString(),
        RequiredAgeMin = ad.RequiredAgeMin,
        RequiredAgeMax = ad.RequiredAgeMax,
        RequiredGender = ad.RequiredGender?.ToString(),
        RequiredSocialStatus = ad.RequiredSocialStatus?.ToString(),
        RequireNearResidence = ad.RequireNearResidence,
        ResidenceGovernorate = ad.ResidenceGovernorate,
        ResidenceArea = ad.ResidenceArea,
        ComputerSkillsNote = ad.ComputerSkillsNote,
        LanguagesNote = ad.LanguagesNote,
        StudentsAllowed = ad.StudentsAllowed,
        WorkShifts = Shifts(ad),
        Commissions = ad.Commissions,
        SocialInsurance = ad.SocialInsurance,
        HealthInsurance = ad.HealthInsurance,
        AnnualRaise = ad.AnnualRaise,
        Allowances = ad.Allowances,
        TransportProvided = ad.TransportProvided,
        AccommodationProvided = ad.AccommodationProvided,
        WeeklyOffDays = OffDays(ad),
        OtherDetails = ad.OtherDetails,
    };

    /// <summary>Renewal (JobAdvertisementService.RenewAsync) — one place, so a new term can't be
    /// forgotten in the copy (the old copy-list bug).</summary>
    public static void CopyTo(JobAdvertisement source, JobAdvertisement target)
    {
        target.RequiredExperience = source.RequiredExperience;
        target.RequiredAgeMin = source.RequiredAgeMin;
        target.RequiredAgeMax = source.RequiredAgeMax;
        target.RequiredGender = source.RequiredGender;
        target.RequiredSocialStatus = source.RequiredSocialStatus;
        target.RequireNearResidence = source.RequireNearResidence;
        target.ResidenceGovernorate = source.ResidenceGovernorate;
        target.ResidenceArea = source.ResidenceArea;
        target.ComputerSkillsNote = source.ComputerSkillsNote;
        target.LanguagesNote = source.LanguagesNote;
        target.StudentsAllowed = source.StudentsAllowed;
        target.WorkShiftsJson = source.WorkShiftsJson;
        target.Commissions = source.Commissions;
        target.SocialInsurance = source.SocialInsurance;
        target.HealthInsurance = source.HealthInsurance;
        target.AnnualRaise = source.AnnualRaise;
        target.Allowances = source.Allowances;
        target.TransportProvided = source.TransportProvided;
        target.AccommodationProvided = source.AccommodationProvided;
        target.WeeklyOffDays = source.WeeklyOffDays;
        target.OtherDetails = source.OtherDetails;
    }
}
