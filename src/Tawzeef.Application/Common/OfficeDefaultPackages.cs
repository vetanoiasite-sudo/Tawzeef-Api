using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.CommercialAds;
using Tawzeef.Domain.Entities.JobAdvertisements;

namespace Tawzeef.Application.Common;

/// <summary>Confirmed 2026-12-06 (product owner): every office has exactly 3 job-ad packages and
/// 3 commercial-ad packages (levels 1–3), always on. Names and levels (and so the commercial
/// placements) are fixed; the office edits only price and duration — plus the CV-view limit on
/// job-ad packages. These are the starting values, used when an office is created and to backfill
/// any office that is missing a level (migration FixedThreePackagesPerOffice does the same in SQL).</summary>
public static class OfficeDefaultPackages
{
    public const int LevelCount = 3;

    public static JobAdvertisementPackage[] JobAdvertisement(Guid officeId) =>
    [
        new() { Id = Guid.NewGuid(), OfficeId = officeId, Level = 1, Name = "الباقة الأساسية", Price = 120m, Currency = "EGP", CvViewLimit = 15, DurationDays = 15 },
        new() { Id = Guid.NewGuid(), OfficeId = officeId, Level = 2, Name = "الباقة المتقدمة", Price = 200m, Currency = "EGP", CvViewLimit = 30, DurationDays = 20 },
        new() { Id = Guid.NewGuid(), OfficeId = officeId, Level = 3, Name = "الباقة المميزة", Price = 350m, Currency = "EGP", CvViewLimit = null, DurationDays = 30 },
    ];

    /// <summary>Levels map to cumulative placements (CommercialAdPlacementRules): 1 = ads section,
    /// 2 = + home page, 3 = + job-seeker pages.</summary>
    public static CommercialAdPackage[] Commercial(Guid officeId) =>
    [
        new() { Id = Guid.NewGuid(), OfficeId = officeId, Level = 1, Name = "أساسية — قسم الإعلانات", Price = 150m, Currency = "EGP", DurationDays = 15 },
        new() { Id = Guid.NewGuid(), OfficeId = officeId, Level = 2, Name = "متقدمة — + الصفحة الرئيسية", Price = 300m, Currency = "EGP", DurationDays = 20 },
        new() { Id = Guid.NewGuid(), OfficeId = officeId, Level = 3, Name = "مميزة — + صفحات الباحثين عن عمل", Price = 500m, Currency = "EGP", DurationDays = 30 },
    ];

    /// <summary>Self-heal for one office's job-ad packages: one active package per level 1–3. Adds
    /// a missing level with its default, re-activates a turned-off one, and turns off anything
    /// extra (another level, or a duplicate). Never deletes — ads keep pointing at their package.
    /// Returns true when something changed (the caller saves).</summary>
    public static async Task<bool> EnsureJobAdvertisementAsync(IUnitOfWork uow, Guid officeId, CancellationToken ct)
    {
        var repository = uow.Repository<JobAdvertisementPackage>();
        var existing = (await repository.ListAsync(p => p.OfficeId == officeId, ct: ct)).ToList();
        var changed = false;
        foreach (var (package, shouldBeActive) in Decide(existing, p => p.Level, p => p.IsActive, p => p.CreationDate))
        {
            package.IsActive = shouldBeActive;
            repository.Update(package);
            changed = true;
        }
        foreach (var missing in JobAdvertisement(officeId).Where(d => existing.All(p => p.Level != d.Level)))
        {
            await repository.AddAsync(missing, ct);
            changed = true;
        }
        return changed;
    }

    /// <summary>Same as <see cref="EnsureJobAdvertisementAsync"/>, for commercial-ad packages.</summary>
    public static async Task<bool> EnsureCommercialAsync(IUnitOfWork uow, Guid officeId, CancellationToken ct)
    {
        var repository = uow.Repository<CommercialAdPackage>();
        var existing = (await repository.ListAsync(p => p.OfficeId == officeId, ct: ct)).ToList();
        var changed = false;
        foreach (var (package, shouldBeActive) in Decide(existing, p => p.Level, p => p.IsActive, p => p.CreationDate))
        {
            package.IsActive = shouldBeActive;
            repository.Update(package);
            changed = true;
        }
        foreach (var missing in Commercial(officeId).Where(d => existing.All(p => p.Level != d.Level)))
        {
            await repository.AddAsync(missing, ct);
            changed = true;
        }
        return changed;
    }

    /// <summary>The packages whose IsActive must flip: per level 1–3 keep one on (an active one
    /// first, then the oldest); everything else off.</summary>
    private static IEnumerable<(T Package, bool ShouldBeActive)> Decide<T>(
        IEnumerable<T> packages, Func<T, int> level, Func<T, bool> isActive, Func<T, DateTime> created)
    {
        foreach (var group in packages.GroupBy(level))
        {
            var keep = group.Key is >= 1 and <= LevelCount
                ? group.OrderByDescending(isActive).ThenBy(created).First()
                : default;
            foreach (var package in group)
            {
                var shouldBeActive = ReferenceEquals(package, keep);
                if (isActive(package) != shouldBeActive) yield return (package, shouldBeActive);
            }
        }
    }
}
