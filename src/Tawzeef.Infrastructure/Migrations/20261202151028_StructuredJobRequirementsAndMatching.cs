using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class StructuredJobRequirementsAndMatching : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "SuggestedCategoryId",
                table: "JobAdvertisements");

            // A different field, not a rename — old free-text experience notes must not become a job title.
            migrationBuilder.DropColumn(
                name: "ExperienceRequirement",
                table: "JobAdvertisements");

            migrationBuilder.AddColumn<string>(
                name: "RequiredJobTitle",
                table: "JobAdvertisements",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Gender",
                table: "JobSeekerProfiles",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "LanguageCode",
                table: "JobSeekerLanguages",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "OtherLanguageName",
                table: "JobSeekerLanguages",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            // Confirmed 2026-12-02: convert the old free-text LanguageName to the fixed LanguageCode
            // list before dropping it; anything unrecognised becomes Other, keeping its name.
            migrationBuilder.Sql(@"EXEC(N'
UPDATE JobSeekerLanguages SET LanguageCode = CASE
    WHEN LTRIM(RTRIM(LanguageName)) IN (N''Arabic'', N''arabic'', N''عربي'', N''عربى'', N''العربية'', N''العربيه'') THEN 0
    WHEN LTRIM(RTRIM(LanguageName)) IN (N''English'', N''english'', N''ENGLISH'', N''انجليزي'', N''انجليزى'', N''إنجليزي'', N''إنجليزى'', N''الانجليزية'', N''الإنجليزية'', N''الانجليزيه'', N''الإنجليزيه'', N''انجلزي'', N''إنجلزي'', N''الانجلزية'', N''الإنجلزية'') THEN 1
    WHEN LTRIM(RTRIM(LanguageName)) IN (N''French'', N''french'', N''فرنساوي'', N''فرنسي'', N''فرنسى'', N''الفرنسية'', N''الفرنسيه'') THEN 2
    WHEN LTRIM(RTRIM(LanguageName)) IN (N''German'', N''german'', N''ألماني'', N''الماني'', N''الألمانية'', N''الالمانية'') THEN 3
    WHEN LTRIM(RTRIM(LanguageName)) IN (N''Italian'', N''italian'', N''إيطالي'', N''ايطالي'', N''الإيطالية'', N''الايطالية'') THEN 4
    WHEN LTRIM(RTRIM(LanguageName)) IN (N''Spanish'', N''spanish'', N''إسباني'', N''اسباني'', N''الإسبانية'', N''الاسبانية'') THEN 5
    WHEN LTRIM(RTRIM(LanguageName)) IN (N''Chinese'', N''chinese'', N''صيني'', N''صينى'', N''الصينية'') THEN 6
    WHEN LTRIM(RTRIM(LanguageName)) IN (N''Russian'', N''russian'', N''روسي'', N''روسى'', N''الروسية'') THEN 7
    WHEN LTRIM(RTRIM(LanguageName)) IN (N''Turkish'', N''turkish'', N''تركي'', N''تركى'', N''التركية'') THEN 8
    ELSE 9
END;

UPDATE JobSeekerLanguages
SET OtherLanguageName = NULLIF(LTRIM(RTRIM(LanguageName)), N'''')
WHERE LanguageCode = 9;
')");

            migrationBuilder.DropColumn(
                name: "LanguageName",
                table: "JobSeekerLanguages");

            migrationBuilder.AddColumn<DateTime>(
                name: "MatchNotificationsSentAt",
                table: "JobAdvertisements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RequiredConscription",
                table: "JobAdvertisements",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RequiredEducationLevel",
                table: "JobAdvertisements",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RequiredMinYearsOfExperience",
                table: "JobAdvertisements",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "JobAdvertisementLanguageRequirements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LanguageCode = table.Column<byte>(type: "tinyint", nullable: false),
                    MinLevel = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertisementLanguageRequirements", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementLanguageRequirements_JobAdvertisementId",
                table: "JobAdvertisementLanguageRequirements",
                column: "JobAdvertisementId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementLanguageRequirements_JobAdvertisementId_LanguageCode",
                table: "JobAdvertisementLanguageRequirements",
                columns: new[] { "JobAdvertisementId", "LanguageCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobAdvertisementLanguageRequirements");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "JobSeekerProfiles");

            migrationBuilder.AddColumn<string>(
                name: "LanguageName",
                table: "JobSeekerLanguages",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(@"EXEC(N'
UPDATE JobSeekerLanguages SET LanguageName = CASE LanguageCode
    WHEN 0 THEN N''العربية''
    WHEN 1 THEN N''الإنجليزية''
    WHEN 2 THEN N''الفرنسية''
    WHEN 3 THEN N''الألمانية''
    WHEN 4 THEN N''الإيطالية''
    WHEN 5 THEN N''الإسبانية''
    WHEN 6 THEN N''الصينية''
    WHEN 7 THEN N''الروسية''
    WHEN 8 THEN N''التركية''
    ELSE COALESCE(OtherLanguageName, N'''')
END;
')");

            migrationBuilder.DropColumn(
                name: "LanguageCode",
                table: "JobSeekerLanguages");

            migrationBuilder.DropColumn(
                name: "OtherLanguageName",
                table: "JobSeekerLanguages");

            migrationBuilder.DropColumn(
                name: "MatchNotificationsSentAt",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "RequiredConscription",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "RequiredEducationLevel",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "RequiredMinYearsOfExperience",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "RequiredJobTitle",
                table: "JobAdvertisements");

            migrationBuilder.AddColumn<string>(
                name: "ExperienceRequirement",
                table: "JobAdvertisements",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "JobAdvertisements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SuggestedCategoryId",
                table: "JobAdvertisements",
                type: "uniqueidentifier",
                nullable: true);
        }
    }
}
