using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddJobAdvertisementRequirementFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "RequiredCareerLevel",
                table: "JobAdvertisements",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiredComputerSkills",
                table: "JobAdvertisements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "RequiredDetailedCareerLevel",
                table: "JobAdvertisements",
                type: "tinyint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequiredCareerLevel",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "RequiredComputerSkills",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "RequiredDetailedCareerLevel",
                table: "JobAdvertisements");
        }
    }
}
