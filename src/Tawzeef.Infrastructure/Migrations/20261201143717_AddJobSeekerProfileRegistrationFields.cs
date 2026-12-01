using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddJobSeekerProfileRegistrationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "CareerLevel",
                table: "JobSeekerProfiles",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ComputerSkillsDetail",
                table: "JobSeekerProfiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConscriptionExemptionReason",
                table: "JobSeekerProfiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "ConscriptionServiceRating",
                table: "JobSeekerProfiles",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "ConscriptionStatus",
                table: "JobSeekerProfiles",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "DetailedCareerLevel",
                table: "JobSeekerProfiles",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasComputerSkills",
                table: "JobSeekerProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "SocialStatus",
                table: "JobSeekerProfiles",
                type: "tinyint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CareerLevel",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "ComputerSkillsDetail",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "ConscriptionExemptionReason",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "ConscriptionServiceRating",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "ConscriptionStatus",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "DetailedCareerLevel",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "HasComputerSkills",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "SocialStatus",
                table: "JobSeekerProfiles");
        }
    }
}
