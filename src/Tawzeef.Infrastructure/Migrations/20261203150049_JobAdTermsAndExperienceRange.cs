using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class JobAdTermsAndExperienceRange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Hand-edited: EF scaffolded WorkingHours -> ResidenceGovernorate and EmploymentType ->
            // RequiredSocialStatus as RENAMES, which would have carried old values into unrelated
            // new fields. They are brand-new columns; the old ones are converted then dropped below.
            migrationBuilder.AddColumn<string>(
                name: "ResidenceGovernorate",
                table: "JobAdvertisements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RequiredSocialStatus",
                table: "JobAdvertisements",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AccommodationProvided",
                table: "JobAdvertisements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Allowances",
                table: "JobAdvertisements",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AnnualRaise",
                table: "JobAdvertisements",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Commissions",
                table: "JobAdvertisements",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ComputerSkillsNote",
                table: "JobAdvertisements",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HealthInsurance",
                table: "JobAdvertisements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LanguagesNote",
                table: "JobAdvertisements",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherDetails",
                table: "JobAdvertisements",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequireNearResidence",
                table: "JobAdvertisements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "RequiredAgeMax",
                table: "JobAdvertisements",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RequiredAgeMin",
                table: "JobAdvertisements",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RequiredExperience",
                table: "JobAdvertisements",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RequiredGender",
                table: "JobAdvertisements",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResidenceArea",
                table: "JobAdvertisements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SocialInsurance",
                table: "JobAdvertisements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "StudentsAllowed",
                table: "JobAdvertisements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TransportProvided",
                table: "JobAdvertisements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "WeeklyOffDays",
                table: "JobAdvertisements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "WorkShiftsJson",
                table: "JobAdvertisements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            // Confirmed 2026-12-03 (product owner): existing ads keep their meaning —
            // min years -> nearest range (0 -> no requirement, 1-2 -> 1-3, 3-4 -> 3-5, 5-9 -> 5-10,
            // 10+ -> 10+); the old free-text working hours move into "أخرى" so they aren't lost.
            // Employment type and the maximum salary are dropped (agreed: test data).
            migrationBuilder.Sql(@"EXEC(N'
UPDATE JobAdvertisements SET RequiredExperience = CASE
    WHEN RequiredMinYearsOfExperience IS NULL OR RequiredMinYearsOfExperience <= 0 THEN NULL
    WHEN RequiredMinYearsOfExperience < 3 THEN 2
    WHEN RequiredMinYearsOfExperience < 5 THEN 3
    WHEN RequiredMinYearsOfExperience < 10 THEN 4
    ELSE 5 END;

UPDATE JobAdvertisements SET OtherDetails = N''مواعيد العمل: '' + WorkingHours
WHERE WorkingHours IS NOT NULL AND LTRIM(RTRIM(WorkingHours)) <> N'''';')");

            migrationBuilder.DropColumn(name: "RequiredMinYearsOfExperience", table: "JobAdvertisements");
            migrationBuilder.DropColumn(name: "SalaryMax", table: "JobAdvertisements");
            migrationBuilder.DropColumn(name: "WorkingHours", table: "JobAdvertisements");
            migrationBuilder.DropColumn(name: "EmploymentType", table: "JobAdvertisements");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccommodationProvided",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "Allowances",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "AnnualRaise",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "Commissions",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "ComputerSkillsNote",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "HealthInsurance",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "LanguagesNote",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "OtherDetails",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "RequireNearResidence",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "RequiredAgeMax",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "RequiredAgeMin",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "RequiredExperience",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "RequiredGender",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "ResidenceArea",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "SocialInsurance",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "StudentsAllowed",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "TransportProvided",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "WeeklyOffDays",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "WorkShiftsJson",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(name: "ResidenceGovernorate", table: "JobAdvertisements");
            migrationBuilder.DropColumn(name: "RequiredSocialStatus", table: "JobAdvertisements");

            migrationBuilder.AddColumn<string>(
                name: "WorkingHours",
                table: "JobAdvertisements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "EmploymentType",
                table: "JobAdvertisements",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RequiredMinYearsOfExperience",
                table: "JobAdvertisements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SalaryMax",
                table: "JobAdvertisements",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
