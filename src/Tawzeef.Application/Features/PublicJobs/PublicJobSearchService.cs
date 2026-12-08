using System.Linq.Expressions;
using Tawzeef.Application.Common;
using Tawzeef.Application.Features.JobAdvertisements;
using Tawzeef.Application.Features.Matching;
using Tawzeef.Domain.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.Employers;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.JobApplications;
using Tawzeef.Domain.Entities.JobSeekers;
using Tawzeef.Domain.Entities.Offices;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Application.Features.PublicJobs;

public class PublicJobSearchService(IUnitOfWork uow) : IPublicJobSearchService
{
    public async Task<ServiceResult<PagedResult<JobListItemDto>>> SearchAsync(JobSearchQueryDto query, Guid? requestingUserId = null, CancellationToken ct = default)
    {
        var pageIndex = Math.Max(query.PageIndex, 0);
        var pageSize = query.PageSize is > 0 and <= 100 ? query.PageSize : 20;
        var now = DateTime.UtcNow;

        // EmployerName has no FK/navigation to filter through directly (Employer is a separate
        // aggregate, same reasoning as City/Category being free text) — resolve matching employer
        // ids first, same two-step approach as everywhere else in this app that filters one
        // entity by another's field without a join.
        List<Guid>? matchingEmployerIds = null;
        if (!string.IsNullOrWhiteSpace(query.EmployerName))
        {
            var matchingEmployers = await uow.Repository<Employer>().ListAsync(
                e => e.DisplayName.Contains(query.EmployerName), ct: ct);
            matchingEmployerIds = matchingEmployers.Select(e => e.Id).ToList();
        }

        // Category is now a real lookup (JobCategory's doc comment) — a Published ad always has
        // CategoryId set (JobAdvertisementReviewService.ApproveAsync requires it before approval),
        // so resolve matching category ids first, same two-step approach as EmployerName above.
        // The query parameter itself is still called "Category" and still free text from the
        // frontend's point of view — matched against the real category name.
        List<Guid>? matchingCategoryIds = null;
        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            var matchingCategories = await uow.Repository<JobCategory>().ListAsync(
                c => c.Name.Contains(query.Category), ct: ct);
            matchingCategoryIds = matchingCategories.Select(c => c.Id).ToList();
        }

        // Shifts are stored as JSON ({"Shift":"Morning",...}) — match the quoted name (2026-12-03).
        var shiftToken = query.WorkShift.HasValue && Enum.IsDefined(query.WorkShift.Value) ? $"\"{query.WorkShift.Value}\"" : null;

        // No background job exists yet to flip Published -> Expired (WORKFLOWS_AND_STATE_MACHINES.md
        // §5), so "active public search" is a read-time filter on ExpiresAt instead.
        Expression<Func<JobAdvertisement, bool>> predicate = a =>
            a.Status == JobAdvertisementStatus.Published
            && (a.ExpiresAt == null || a.ExpiresAt > now)
            && (string.IsNullOrWhiteSpace(query.Governorate) || (a.Governorate != null && a.Governorate.Contains(query.Governorate)))
            && (string.IsNullOrWhiteSpace(query.City) || (a.City != null && a.City.Contains(query.City)))
            && (matchingCategoryIds == null || (a.CategoryId != null && matchingCategoryIds.Contains(a.CategoryId.Value)))
            && (shiftToken == null || (a.WorkShiftsJson != null && a.WorkShiftsJson.Contains(shiftToken)))
            && (matchingEmployerIds == null || matchingEmployerIds.Contains(a.EmployerId))
            && (query.OfficeId == null || a.OfficeId == query.OfficeId);

        // A keyword search also matches a known synonym — "شيف" finds a job titled "طباخ"
        // (JobTitleSynonyms' doc comment: a curated list, confirmed 2026-11-23, not a search
        // engine). Each expanded term becomes its own Title.Contains(term) check, OR'd together
        // via PredicateCombinator into one flat expression EF Core can still translate to SQL.
        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var terms = JobTitleSynonyms.Expand(query.Keyword);
            Expression<Func<JobAdvertisement, bool>>? keywordPredicate = null;
            foreach (var term in terms)
            {
                Expression<Func<JobAdvertisement, bool>> termPredicate = a => a.Title.Contains(term);
                keywordPredicate = keywordPredicate is null ? termPredicate : keywordPredicate.OrElse(termPredicate);
            }
            predicate = predicate.AndAlso(keywordPredicate!);
        }

        // Confirmed 2026-12-02: a logged-in job seeker sees the same filtered list ranked by their
        // JobMatchCalculator percent (then matched count, then recency); everyone else gets the
        // plain PublishedAt-desc order with no match fields.
        var jobSeekerProfile = requestingUserId.HasValue
            ? await uow.Repository<JobSeekerProfile>().FindAsync(p => p.UserId == requestingUserId.Value, ct: ct)
            : null;

        PagedResult<JobAdvertisement> page;
        var matchesByAd = new Dictionary<Guid, JobMatchResult>();
        if (jobSeekerProfile is null)
        {
            page = await uow.Repository<JobAdvertisement>().PageAsync(
                pageIndex,
                pageSize,
                predicate,
                orderBy: a => a.PublishedAt!,
                descending: true,
                ct: ct);
        }
        else
        {
            // PageAsync only sorts by one key and the match percent isn't a DB expression, so the
            // matching set is paged in memory instead. Fine at this platform's scale; worth
            // revisiting if the listing ever grows large.
            var (seekerLanguages, seekerExperiences) = await LoadSeekerMatchDataAsync(jobSeekerProfile.Id, ct);
            var matching = await uow.Repository<JobAdvertisement>().ListAsync(predicate, ct: ct);
            var adLanguagesByAd = await JobAdvertisementRequirements.LoadLanguagesByAdAsync(uow, matching.Select(a => a.Id).ToList(), ct);

            foreach (var a in matching)
            {
                matchesByAd[a.Id] = JobMatchCalculator.Calculate(
                    a, adLanguagesByAd.GetValueOrDefault(a.Id) ?? [], jobSeekerProfile, seekerLanguages, seekerExperiences);
            }

            var ranked = matching
                .OrderByDescending(a => matchesByAd[a.Id].Percent)
                .ThenByDescending(a => matchesByAd[a.Id].Matched)
                .ThenByDescending(a => a.PublishedAt)
                .ToList();

            page = new PagedResult<JobAdvertisement>
            {
                Items = ranked.Skip(pageIndex * pageSize).Take(pageSize).ToList(),
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalCount = ranked.Count,
            };
        }

        var employerIds = page.Items.Select(a => a.EmployerId).Distinct().ToList();
        var employers = employerIds.Count == 0 ? [] : await uow.Repository<Employer>().ListAsync(e => employerIds.Contains(e.Id), ct: ct);
        var namesByEmployer = employers.ToDictionary(e => e.Id, e => e.DisplayName);
        var logoUrlsByEmployer = employers
            .Where(e => e.LogoStorageKey is not null)
            .ToDictionary(e => e.Id, e => FileVersion.Url($"/api/employers/{e.Id}/logo", e.LogoStorageKey)!);

        var categoryIds = page.Items.Where(a => a.CategoryId.HasValue).Select(a => a.CategoryId!.Value).Distinct().ToList();
        var categoryNamesById = categoryIds.Count == 0
            ? new Dictionary<Guid, string>()
            : (await uow.Repository<JobCategory>().ListAsync(c => categoryIds.Contains(c.Id), ct: ct)).ToDictionary(c => c.Id, c => c.Name);

        var officeIds = page.Items.Select(a => a.OfficeId).Distinct().ToList();
        var officeNamesById = officeIds.Count == 0
            ? new Dictionary<Guid, string>()
            : (await uow.Repository<EmploymentOffice>().ListAsync(o => officeIds.Contains(o.Id), ct: ct))
                .ToDictionary(o => o.Id, o => o.ArName ?? o.Name);

        return ServiceResult<PagedResult<JobListItemDto>>.Success(new PagedResult<JobListItemDto>
        {
            Items = page.Items.Select(a =>
            {
                var match = matchesByAd.GetValueOrDefault(a.Id);
                if (match is not null && !JobMatchCalculator.IsDisplayable(a, jobSeekerProfile!, match)) match = null;
                return new JobListItemDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    EmployerDisplayName = namesByEmployer.GetValueOrDefault(a.EmployerId, string.Empty),
                    EmployerLogoUrl = logoUrlsByEmployer.GetValueOrDefault(a.EmployerId),
                    OfficeId = a.OfficeId,
                    OfficeName = officeNamesById.GetValueOrDefault(a.OfficeId, string.Empty),
                    City = a.City,
                    Category = a.CategoryId.HasValue ? categoryNamesById.GetValueOrDefault(a.CategoryId.Value) : null,
                    SalaryMin = a.SalaryMin,
                    RequiredExperience = a.RequiredExperience?.ToString(),
                    WorkShifts = JobAdvertisementTerms.Shifts(a).Select(s => s.Shift).ToList(),
                    SocialInsurance = a.SocialInsurance,
                    HealthInsurance = a.HealthInsurance,
                    TransportProvided = a.TransportProvided,
                    AccommodationProvided = a.AccommodationProvided,
                    PublishedAt = a.PublishedAt,
                    ExpiresAt = a.ExpiresAt,
                    MatchPercent = match?.Percent,
                    MatchedConditions = match?.Matched,
                    TotalConditions = match?.Total,
                };
            }).ToList(),
            PageIndex = page.PageIndex,
            PageSize = page.PageSize,
            TotalCount = page.TotalCount,
        });
    }

    public async Task<ServiceResult<PublicPlatformStatsDto>> GetPlatformStatsAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var activeJobs = await uow.Repository<JobAdvertisement>().CountAsync(
            a => a.Status == JobAdvertisementStatus.Published && (a.ExpiresAt == null || a.ExpiresAt > now), ct);
        // Approved at ANY office counts once each here — a platform-wide headline stat, not scoped
        // to one office (confirmed 2026-11-24: an employer/job seeker may be approved at several).
        var approvedEmployers = (await uow.Repository<EmployerOfficeApplication>().ListAsync(
            a => a.VerificationStatus == EmployerVerificationStatus.Approved, ct: ct))
            .Select(a => a.EmployerId).Distinct().Count();
        var approvedJobSeekers = (await uow.Repository<JobSeekerOfficeApplication>().ListAsync(
            a => a.ReviewStatus == JobSeekerReviewStatus.Approved, ct: ct))
            .Select(a => a.JobSeekerId).Distinct().Count();

        return ServiceResult<PublicPlatformStatsDto>.Success(new PublicPlatformStatsDto
        {
            ActiveJobsCount = activeJobs,
            ApprovedEmployersCount = approvedEmployers,
            ApprovedJobSeekersCount = approvedJobSeekers,
        });
    }

    /// <summary>Distinct cities actually carried by a live ad, with how many — drives the home
    /// page "browse by city" section instead of a static governorate list.</summary>
    public async Task<ServiceResult<List<CityCountDto>>> GetCitiesAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var liveAds = await uow.Repository<JobAdvertisement>().ListAsync(
            a => a.Status == JobAdvertisementStatus.Published
                && (a.ExpiresAt == null || a.ExpiresAt > now)
                && a.City != null && a.City != string.Empty,
            ct: ct);

        var cities = liveAds
            .GroupBy(a => a.City!)
            .Select(g => new CityCountDto { City = g.Key, JobCount = g.Count() })
            .OrderByDescending(c => c.JobCount)
            .ToList();

        return ServiceResult<List<CityCountDto>>.Success(cities);
    }

    public async Task<ServiceResult<JobDetailsDto>> GetByIdAsync(Guid id, Guid? requestingUserId = null, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        // API_DOCUMENTATION.md §3.7: a non-Published (or expired) id must not even confirm its own
        // existence to an anonymous caller — plain 404, same as "not found".
        var ad = await uow.Repository<JobAdvertisement>().FindAsync(
            a => a.Id == id && a.Status == JobAdvertisementStatus.Published && (a.ExpiresAt == null || a.ExpiresAt > now), ct: ct);
        if (ad is null) return ServiceResult<JobDetailsDto>.NotFound("الوظيفة دي مش موجودة.");

        var employer = await uow.Repository<Employer>().FindAsync(e => e.Id == ad.EmployerId, ct: ct);
        var category = ad.CategoryId.HasValue
            ? await uow.Repository<JobCategory>().FindAsync(c => c.Id == ad.CategoryId.Value, ct: ct)
            : null;
        var office = await uow.Repository<EmploymentOffice>().FindAsync(o => o.Id == ad.OfficeId, ct: ct);

        // Confirmed 2026-12-01: same "active application" definition as JobApplicationService's
        // own duplicate-apply check (WithdrawnAt == null) — a withdrawn application leaves the
        // seeker free to apply again, so it must not show here as "already applied".
        var adLanguages = await JobAdvertisementRequirements.LoadLanguagesAsync(uow, ad.Id, ct);

        Guid? myApplicationId = null;
        JobMatchResult? match = null;
        if (requestingUserId.HasValue)
        {
            var profile = await uow.Repository<JobSeekerProfile>().FindAsync(p => p.UserId == requestingUserId.Value, ct: ct);
            if (profile is not null)
            {
                var activeApplication = await uow.Repository<JobApplication>().FindAsync(
                    a => a.JobAdvertisementId == ad.Id && a.JobSeekerId == profile.Id && a.WithdrawnAt == null, ct: ct);
                myApplicationId = activeApplication?.Id;

                var (seekerLanguages, seekerExperiences) = await LoadSeekerMatchDataAsync(profile.Id, ct);
                match = JobMatchCalculator.Calculate(ad, adLanguages, profile, seekerLanguages, seekerExperiences);
                if (!JobMatchCalculator.IsDisplayable(ad, profile, match)) match = null;
            }
        }

        return ServiceResult<JobDetailsDto>.Success(new JobDetailsDto
        {
            Id = ad.Id,
            Title = ad.Title,
            Description = ad.Description,
            Address = ad.Address,
            Governorate = ad.Governorate,
            City = ad.City,
            Category = category?.Name,
            SalaryMin = ad.SalaryMin,
            Terms = JobAdvertisementTerms.ToDto(ad),
            RequiredJobTitle = ad.RequiredJobTitle,
            RequiredCareerLevel = ad.RequiredCareerLevel?.ToString(),
            RequiredDetailedCareerLevel = ad.RequiredDetailedCareerLevel?.ToString(),
            RequiredComputerSkills = ad.RequiredComputerSkills,
            RequiredEducationLevel = ad.RequiredEducationLevel?.ToString(),
            RequiredConscription = ad.RequiredConscription?.ToString(),
            RequiredLanguages = JobAdvertisementRequirements.ToDtos(adLanguages),
            MatchPercent = match?.Percent,
            MatchedConditions = match?.Matched,
            TotalConditions = match?.Total,
            EmployerDisplayName = employer?.DisplayName ?? string.Empty,
            EmployerLogoUrl = employer is null ? null : FileVersion.Url($"/api/employers/{employer.Id}/logo", employer.LogoStorageKey),
            OfficeId = ad.OfficeId,
            OfficeName = office?.ArName ?? office?.Name ?? string.Empty,
            PublishedAt = ad.PublishedAt,
            ExpiresAt = ad.ExpiresAt,
            MyApplicationId = myApplicationId,
        });
    }

    private async Task<(List<JobSeekerLanguage> Languages, List<JobSeekerExperience> Experiences)> LoadSeekerMatchDataAsync(
        Guid jobSeekerId, CancellationToken ct)
    {
        var languages = await uow.Repository<JobSeekerLanguage>().ListAsync(l => l.JobSeekerId == jobSeekerId && l.IsActive, ct: ct);
        var experiences = await uow.Repository<JobSeekerExperience>().ListAsync(e => e.JobSeekerId == jobSeekerId && e.IsActive, ct: ct);
        return (languages.ToList(), experiences.ToList());
    }
}
