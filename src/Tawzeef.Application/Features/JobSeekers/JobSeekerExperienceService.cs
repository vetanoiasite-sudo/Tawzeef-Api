using Tawzeef.Application.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.JobSeekers;

namespace Tawzeef.Application.Features.JobSeekers;

public class JobSeekerExperienceService(IUnitOfWork uow) : IJobSeekerExperienceService
{
    public async Task<ServiceResult<List<JobSeekerExperienceDto>>> GetMyExperiencesAsync(Guid userId, CancellationToken ct = default)
    {
        var profile = await uow.Repository<JobSeekerProfile>().FindAsync(p => p.UserId == userId, ct: ct);
        if (profile is null) return ServiceResult<List<JobSeekerExperienceDto>>.NotFound("لا يوجد ملف باحث عن عمل لهذا المستخدم.");

        var experiences = await uow.Repository<JobSeekerExperience>().ListAsync(e => e.JobSeekerId == profile.Id && e.IsActive, ct: ct);
        return ServiceResult<List<JobSeekerExperienceDto>>.Success(
            experiences.OrderBy(e => e.CreationDate).Select(ToDto).ToList());
    }

    public async Task<ServiceResult<JobSeekerExperienceDto>> CreateAsync(Guid userId, CreateJobSeekerExperienceDto dto, CancellationToken ct = default)
    {
        var profile = await uow.Repository<JobSeekerProfile>().FindAsync(p => p.UserId == userId, ct: ct);
        if (profile is null) return ServiceResult<JobSeekerExperienceDto>.NotFound("لا يوجد ملف باحث عن عمل لهذا المستخدم.");

        var experience = new JobSeekerExperience
        {
            Id = Guid.NewGuid(),
            JobSeekerId = profile.Id,
            CompanyName = dto.CompanyName.Trim(),
            JobTitle = dto.JobTitle.Trim(),
            Responsibilities = dto.Responsibilities?.Trim(),
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            CreatedBy = userId,
        };
        await uow.Repository<JobSeekerExperience>().AddAsync(experience, ct);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobSeekerExperienceDto>.Success(ToDto(experience));
    }

    public async Task<ServiceResult<JobSeekerExperienceDto>> UpdateAsync(Guid userId, Guid id, UpdateJobSeekerExperienceDto dto, CancellationToken ct = default)
    {
        var experience = await FindOwnExperienceAsync(userId, id, ct);
        if (experience is null) return ServiceResult<JobSeekerExperienceDto>.NotFound("الخبرة غير موجودة.");

        experience.CompanyName = dto.CompanyName.Trim();
        experience.JobTitle = dto.JobTitle.Trim();
        experience.Responsibilities = dto.Responsibilities?.Trim();
        experience.StartDate = dto.StartDate;
        experience.EndDate = dto.EndDate;
        experience.ModifiedBy = userId;
        experience.ModifiedDate = DateTime.UtcNow;
        uow.Repository<JobSeekerExperience>().Update(experience);
        await uow.SaveChangesAsync(ct);

        return ServiceResult<JobSeekerExperienceDto>.Success(ToDto(experience));
    }

    public async Task<ServiceResult> DeleteAsync(Guid userId, Guid id, CancellationToken ct = default)
    {
        var experience = await FindOwnExperienceAsync(userId, id, ct);
        if (experience is null) return ServiceResult.NotFound("الخبرة غير موجودة.");

        experience.IsActive = false;
        experience.ModifiedBy = userId;
        experience.ModifiedDate = DateTime.UtcNow;
        uow.Repository<JobSeekerExperience>().Update(experience);
        await uow.SaveChangesAsync(ct);

        return ServiceResult.Success();
    }

    private async Task<JobSeekerExperience?> FindOwnExperienceAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var profile = await uow.Repository<JobSeekerProfile>().FindAsync(p => p.UserId == userId, ct: ct);
        if (profile is null) return null;

        return await uow.Repository<JobSeekerExperience>().FindAsync(e => e.Id == id && e.JobSeekerId == profile.Id && e.IsActive, ct: ct);
    }

    private static JobSeekerExperienceDto ToDto(JobSeekerExperience e) => new()
    {
        Id = e.Id,
        CompanyName = e.CompanyName,
        JobTitle = e.JobTitle,
        Responsibilities = e.Responsibilities,
        StartDate = e.StartDate,
        EndDate = e.EndDate,
    };
}
