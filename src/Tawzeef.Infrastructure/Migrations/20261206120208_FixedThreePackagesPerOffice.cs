using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <summary>Confirmed 2026-12-06 (product owner): every office has exactly 3 job-ad and 3
    /// commercial-ad packages (levels 1–3), always on; the office edits price/duration (+ CV limit)
    /// only. Offices created before packages were seeded had none — and no way to add one — on the
    /// live server. Mirrors Application.Common.OfficeDefaultPackages: one active package per level
    /// (an active one first, else the oldest), anything else turned off (never deleted: ads keep
    /// their package), and the missing levels inserted with the default values. SQL is wrapped in
    /// EXEC so the idempotent deploy script compiles on any database state.</summary>
    public partial class FixedThreePackagesPerOffice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"EXEC(N'
WITH ranked AS (
    SELECT Id, Level, ROW_NUMBER() OVER (PARTITION BY OfficeId, Level ORDER BY IsActive DESC, CreationDate) AS rn
    FROM JobAdvertisementPackages)
UPDATE p SET IsActive = CASE WHEN r.Level BETWEEN 1 AND 3 AND r.rn = 1 THEN 1 ELSE 0 END
FROM JobAdvertisementPackages p JOIN ranked r ON r.Id = p.Id;

INSERT INTO JobAdvertisementPackages (Id, OfficeId, Name, Level, Price, Currency, CvViewLimit, DurationDays, IsActive, CreationDate)
SELECT NEWID(), o.Id, d.Name, d.Level, d.Price, N''EGP'', d.CvViewLimit, d.DurationDays, 1, SYSUTCDATETIME()
FROM EmploymentOffices o
CROSS JOIN (VALUES
    (1, N''الباقة الأساسية'', CAST(120 AS decimal(18,2)), CAST(15 AS int), 15),
    (2, N''الباقة المتقدمة'', CAST(200 AS decimal(18,2)), CAST(30 AS int), 20),
    (3, N''الباقة المميزة'', CAST(350 AS decimal(18,2)), CAST(NULL AS int), 30)
) AS d(Level, Name, Price, CvViewLimit, DurationDays)
WHERE NOT EXISTS (SELECT 1 FROM JobAdvertisementPackages p WHERE p.OfficeId = o.Id AND p.Level = d.Level);

WITH ranked AS (
    SELECT Id, Level, ROW_NUMBER() OVER (PARTITION BY OfficeId, Level ORDER BY IsActive DESC, CreationDate) AS rn
    FROM CommercialAdPackages)
UPDATE p SET IsActive = CASE WHEN r.Level BETWEEN 1 AND 3 AND r.rn = 1 THEN 1 ELSE 0 END
FROM CommercialAdPackages p JOIN ranked r ON r.Id = p.Id;

INSERT INTO CommercialAdPackages (Id, OfficeId, Name, Level, Price, Currency, DurationDays, IsActive, CreationDate)
SELECT NEWID(), o.Id, d.Name, d.Level, d.Price, N''EGP'', d.DurationDays, 1, SYSUTCDATETIME()
FROM EmploymentOffices o
CROSS JOIN (VALUES
    (1, N''أساسية — قسم الإعلانات'', CAST(150 AS decimal(18,2)), 15),
    (2, N''متقدمة — + الصفحة الرئيسية'', CAST(300 AS decimal(18,2)), 20),
    (3, N''مميزة — + صفحات الباحثين عن عمل'', CAST(500 AS decimal(18,2)), 30)
) AS d(Level, Name, Price, DurationDays)
WHERE NOT EXISTS (SELECT 1 FROM CommercialAdPackages p WHERE p.OfficeId = o.Id AND p.Level = d.Level);
')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Data-only: the added packages may already be referenced by ads, so nothing is undone.
        }
    }
}
