using Microsoft.EntityFrameworkCore;
using Tawzeef.Domain.Common;
using Tawzeef.Domain.Contracts;
using Tawzeef.Domain.Entities.JobAdvertisements;
using Tawzeef.Domain.Entities.Offices;
using Tawzeef.Domain.Entities.Platform;

namespace Tawzeef.Infrastructure.Persistence.Initializers;

/// <summary>
/// Seeds the permission catalogue only. Creating the first SuperAdmin account is a deliberate
/// manual/out-of-band step (BACKEND_GUIDELINES.md §14 — no placeholder credential is ever seeded).
/// </summary>
public class DbInitializer(AppDbContext context) : IDbInitializer
{
    public async Task InitializeAsync(CancellationToken ct = default)
    {
        await context.Database.MigrateAsync(ct);

        var existingCodes = await context.PermissionDefinitions.Select(p => p.Code).ToListAsync(ct);
        var missing = PermissionCatalogue.All.Where(p => !existingCodes.Contains(p.Code));

        foreach (var seed in missing)
        {
            context.PermissionDefinitions.Add(new PermissionDefinition
            {
                Code = seed.Code,
                Module = seed.Module,
                Action = seed.Action,
                Description = seed.Description,
            });
        }

        await context.SaveChangesAsync(ct);

        var existingSettingKeys = await context.PlatformSettings.Select(s => s.Key).ToListAsync(ct);
        var missingSettings = PlatformSettingKeys.All.Where(s => !existingSettingKeys.Contains(s.Key));

        foreach (var seed in missingSettings)
        {
            context.PlatformSettings.Add(new PlatformSetting
            {
                Id = Guid.NewGuid(),
                Key = seed.Key,
                Value = seed.DefaultValue,
                Description = seed.Description,
            });
        }

        await context.SaveChangesAsync(ct);

        var existingGovernorateNames = await context.Governorates.Select(g => g.Name).ToListAsync(ct);
        var missingGovernorates = EgyptGovernorateSeed.Names.Where(n => !existingGovernorateNames.Contains(n)).ToList();

        foreach (var name in missingGovernorates)
        {
            context.Governorates.Add(new Governorate
            {
                Id = Guid.NewGuid(),
                Name = name,
                DisplayOrder = EgyptGovernorateSeed.Names.ToList().IndexOf(name),
            });
        }

        await context.SaveChangesAsync(ct);

        var governoratesByName = await context.Governorates.ToDictionaryAsync(g => g.Name, ct);
        var existingCityKeys = (await context.Cities.Select(c => new { c.GovernorateId, c.Name }).ToListAsync(ct))
            .Select(c => (c.GovernorateId, c.Name)).ToHashSet();

        foreach (var (governorateName, cityNames) in EgyptCitySeed.CitiesByGovernorate)
        {
            if (!governoratesByName.TryGetValue(governorateName, out var governorate)) continue;

            for (var i = 0; i < cityNames.Length; i++)
            {
                if (existingCityKeys.Contains((governorate.Id, cityNames[i]))) continue;
                context.Cities.Add(new City
                {
                    Id = Guid.NewGuid(),
                    GovernorateId = governorate.Id,
                    Name = cityNames[i],
                    DisplayOrder = i,
                });
            }
        }

        await context.SaveChangesAsync(ct);

        var existingCategoryNames = await context.JobCategories.Select(c => c.Name).ToListAsync(ct);
        var missingCategories = JobCategorySeed.Names.Where(n => !existingCategoryNames.Contains(n)).ToList();

        foreach (var name in missingCategories)
        {
            context.JobCategories.Add(new JobCategory
            {
                Id = Guid.NewGuid(),
                Name = name,
                DisplayOrder = JobCategorySeed.Names.ToList().IndexOf(name),
            });
        }

        await context.SaveChangesAsync(ct);

        var existingTitleCategoryNames = await context.JobTitleCategories.Select(c => c.Name).ToListAsync(ct);
        var missingTitleCategories = JobTitleSeed.CategoryNames.Where(n => !existingTitleCategoryNames.Contains(n)).ToList();

        foreach (var name in missingTitleCategories)
        {
            context.JobTitleCategories.Add(new JobTitleCategory
            {
                Id = Guid.NewGuid(),
                Name = name,
                DisplayOrder = JobTitleSeed.CategoryNames.ToList().IndexOf(name),
            });
        }

        await context.SaveChangesAsync(ct);

        var titleCategoriesByName = await context.JobTitleCategories.ToDictionaryAsync(c => c.Name, ct);
        var existingTitleOptionKeys = (await context.JobTitleOptions.Select(o => new { o.CategoryId, o.Name }).ToListAsync(ct))
            .Select(o => (o.CategoryId, o.Name)).ToHashSet();

        foreach (var (categoryName, optionNames) in JobTitleSeed.OptionsByCategory)
        {
            if (!titleCategoriesByName.TryGetValue(categoryName, out var category)) continue;

            for (var i = 0; i < optionNames.Length; i++)
            {
                if (existingTitleOptionKeys.Contains((category.Id, optionNames[i]))) continue;
                context.JobTitleOptions.Add(new JobTitleOption
                {
                    Id = Guid.NewGuid(),
                    CategoryId = category.Id,
                    Name = optionNames[i],
                    DisplayOrder = i,
                });
            }
        }

        await context.SaveChangesAsync(ct);
    }
}
