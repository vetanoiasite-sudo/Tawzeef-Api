using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddJobAdvertisementPackages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CvViewedAt",
                table: "JobApplications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CvViewLimit",
                table: "JobAdvertisements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CvViewsUsed",
                table: "JobAdvertisements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "JobAdvertisementPackageId",
                table: "JobAdvertisements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "JobAdvertisementPackages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OfficeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    CvViewLimit = table.Column<int>(type: "int", nullable: true),
                    DurationDays = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertisementPackages", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementPackages_OfficeId_IsActive_Level",
                table: "JobAdvertisementPackages",
                columns: new[] { "OfficeId", "IsActive", "Level" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobAdvertisementPackages");

            migrationBuilder.DropColumn(
                name: "CvViewedAt",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "CvViewLimit",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "CvViewsUsed",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "JobAdvertisementPackageId",
                table: "JobAdvertisements");
        }
    }
}
