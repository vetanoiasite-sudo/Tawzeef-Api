using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExperienceOngoingAndLegacyBackfills : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "EndDate",
                table: "JobSeekerExperiences",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            // Confirmed 2026-12-03: legacy job seekers with no DesiredCategoryId never match any
            // ad. Link only those whose saved JobTitle is exactly one active JobTitleOption name
            // belonging to a single category — anything ambiguous stays NULL for the seeker to pick.
            migrationBuilder.Sql(@"EXEC(N'
UPDATE p SET p.DesiredCategoryId = m.CategoryId
FROM JobSeekerProfiles p
JOIN (
    SELECT o.Name,
           CAST(MIN(CAST(o.CategoryId AS nvarchar(36))) AS uniqueidentifier) AS CategoryId
    FROM JobTitleOptions o
    JOIN JobCategories c ON c.Id = o.CategoryId
    WHERE o.IsActive = 1
    GROUP BY o.Name
    HAVING COUNT(DISTINCT o.CategoryId) = 1
) m ON m.Name = LTRIM(RTRIM(p.JobTitle))
WHERE p.DesiredCategoryId IS NULL;')");

            // Ads approved before MatchNotificationsSentAt existed already sent their (old-rule)
            // notifications — mark them so a later re-approval doesn't notify a second time.
            migrationBuilder.Sql(@"EXEC(N'
UPDATE JobAdvertisements SET MatchNotificationsSentAt = ApprovedAt
WHERE MatchNotificationsSentAt IS NULL AND ApprovedAt IS NOT NULL;')");

            // Registration's follow-up profile save used to omit Email, wiping the address stored
            // at registration (fixed 2026-12-03) — restore it from the account.
            migrationBuilder.Sql(@"EXEC(N'
UPDATE p SET p.Email = u.Email
FROM JobSeekerProfiles p
JOIN AspNetUsers u ON u.Id = p.UserId
WHERE p.Email IS NULL AND u.Email IS NOT NULL;')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "EndDate",
                table: "JobSeekerExperiences",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);
        }
    }
}
