namespace Tawzeef.Domain.Common;

/// <summary>peppy-greeting-lighthouse.md's plan §4 — the 3 places a published commercial ad can
/// show.</summary>
public enum CommercialAdPlacement
{
    JobsSection,
    Homepage,
    JobSeekerPages,
}

/// <summary>peppy-greeting-lighthouse.md's plan §2 — a package's Level decides placement
/// cumulatively (the plan's table): Level 1 unlocks JobsSection only, Level 2 adds Homepage, Level
/// 3 adds JobSeekerPages. A published ad snapshots its package's Level onto
/// CommercialAd.PlacementLevel at payment time (same reasoning as JobAdvertisement.CvViewLimit —
/// editing/deactivating the package afterward must never change where an already-paid ad shows),
/// so every placement check goes through this helper against that snapshot, never a live package
/// lookup.</summary>
public static class CommercialAdPlacementRules
{
    public static bool LevelCoversPlacement(int level, CommercialAdPlacement placement) => placement switch
    {
        CommercialAdPlacement.JobsSection => level >= 1,
        CommercialAdPlacement.Homepage => level >= 2,
        CommercialAdPlacement.JobSeekerPages => level >= 3,
        _ => false,
    };

    /// <summary>All placements a given level covers, lowest first — used to describe a package to
    /// the office managing it (e.g. "Level 2 shows in: JobsSection, Homepage").</summary>
    public static IReadOnlyList<CommercialAdPlacement> PlacementsForLevel(int level) =>
        Enum.GetValues<CommercialAdPlacement>().Where(p => LevelCoversPlacement(level, p)).ToList();
}
