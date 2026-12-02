using Tawzeef.Application.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.JobSeekers;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.JobSeekers;

public class JobSeekerLanguageService(IUnitOfWork uow) : IJobSeekerLanguageService
{
    public async Task<ServiceResult<List<JobSeekerLanguageDto>>> GetMyLanguagesAsync(Guid userId, CancellationToken ct = default)
    {
        var profile = await uow.Repository<JobSeekerProfile>().FindAsync(p => p.UserId == userId, ct: ct);
        if (profile is null) return ServiceResult<List<JobSeekerLanguageDto>>.NotFound("لا يوجد ملف باحث عن عمل لهذا المستخدم.");

        var languages = await uow.Repository<JobSeekerLanguage>().ListAsync(l => l.JobSeekerId == profile.Id && l.IsActive, ct: ct);
        return ServiceResult<List<JobSeekerLanguageDto>>.Success(
            languages.OrderBy(l => l.CreationDate).Select(ToDto).ToList());
    }

    public async Task<ServiceResult<JobSeekerLanguageDto>> CreateAsync(Guid userId, CreateJobSeekerLanguageDto dto, CancellationToken ct = default)
    {
        var profile = await uow.Repository<JobSeekerProfile>().FindAsync(p => p.UserId == userId, ct: ct);
        if (profile is null) return ServiceResult<JobSeekerLanguageDto>.NotFound("لا يوجد ملف باحث عن عمل لهذا المستخدم.");

        var (otherLanguageName, error) = ResolveOtherLanguageName(dto);
        if (error is not null) return ServiceResult<JobSeekerLanguageDto>.Invalid(error);

        var language = new JobSeekerLanguage
        {
            Id = Guid.NewGuid(),
            JobSeekerId = profile.Id,
            LanguageCode = dto.LanguageCode,
            OtherLanguageName = otherLanguageName,
            ReadingLevel = dto.ReadingLevel,
            WritingLevel = dto.WritingLevel,
            ListeningLevel = dto.ListeningLevel,
            SpeakingLevel = dto.SpeakingLevel,
            CreatedBy = userId,
        };
        await uow.Repository<JobSeekerLanguage>().AddAsync(language, ct);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobSeekerLanguageDto>.Success(ToDto(language));
    }

    public async Task<ServiceResult<JobSeekerLanguageDto>> UpdateAsync(Guid userId, Guid id, UpdateJobSeekerLanguageDto dto, CancellationToken ct = default)
    {
        var language = await FindOwnLanguageAsync(userId, id, ct);
        if (language is null) return ServiceResult<JobSeekerLanguageDto>.NotFound("اللغة غير موجودة.");

        var (otherLanguageName, error) = ResolveOtherLanguageName(dto);
        if (error is not null) return ServiceResult<JobSeekerLanguageDto>.Invalid(error);

        language.LanguageCode = dto.LanguageCode;
        language.OtherLanguageName = otherLanguageName;
        language.ReadingLevel = dto.ReadingLevel;
        language.WritingLevel = dto.WritingLevel;
        language.ListeningLevel = dto.ListeningLevel;
        language.SpeakingLevel = dto.SpeakingLevel;
        language.ModifiedBy = userId;
        language.ModifiedDate = DateTime.UtcNow;
        uow.Repository<JobSeekerLanguage>().Update(language);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobSeekerLanguageDto>.Success(ToDto(language));
    }

    public async Task<ServiceResult> DeleteAsync(Guid userId, Guid id, CancellationToken ct = default)
    {
        var language = await FindOwnLanguageAsync(userId, id, ct);
        if (language is null) return ServiceResult.NotFound("اللغة غير موجودة.");

        language.IsActive = false;
        language.ModifiedBy = userId;
        language.ModifiedDate = DateTime.UtcNow;
        uow.Repository<JobSeekerLanguage>().Update(language);
        await uow.SaveChangesAsync(ct);

        return ServiceResult.Success();
    }

    private async Task<JobSeekerLanguage?> FindOwnLanguageAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var profile = await uow.Repository<JobSeekerProfile>().FindAsync(p => p.UserId == userId, ct: ct);
        if (profile is null) return null;

        return await uow.Repository<JobSeekerLanguage>().FindAsync(l => l.Id == id && l.JobSeekerId == profile.Id && l.IsActive, ct: ct);
    }

    private static (string? OtherLanguageName, string? Error) ResolveOtherLanguageName(CreateJobSeekerLanguageDto dto)
    {
        if (!Enum.IsDefined(dto.LanguageCode)) return (null, "اللغة دي مش موجودة.");
        if (dto.LanguageCode != LanguageCode.Other) return (null, null);

        var name = dto.OtherLanguageName?.Trim();
        return string.IsNullOrEmpty(name) ? (null, "اكتب اسم اللغة.") : (name, null);
    }

    private static JobSeekerLanguageDto ToDto(JobSeekerLanguage l) => new()
    {
        Id = l.Id,
        LanguageCode = l.LanguageCode.ToString(),
        OtherLanguageName = l.OtherLanguageName,
        ReadingLevel = l.ReadingLevel,
        WritingLevel = l.WritingLevel,
        ListeningLevel = l.ListeningLevel,
        SpeakingLevel = l.SpeakingLevel,
    };
}
