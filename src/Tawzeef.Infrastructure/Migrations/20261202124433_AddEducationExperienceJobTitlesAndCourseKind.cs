using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEducationExperienceJobTitlesAndCourseKind : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "BasicEducationStage",
                table: "JobSeekerProfiles",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "EducationLevel",
                table: "JobSeekerProfiles",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacultyName",
                table: "JobSeekerProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "GraduationYear",
                table: "JobSeekerProfiles",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "IntermediateEducationTrack",
                table: "JobSeekerProfiles",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostIntermediateDetail",
                table: "JobSeekerProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "PostIntermediateType",
                table: "JobSeekerProfiles",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specialization",
                table: "JobSeekerProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "University",
                table: "JobSeekerProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "AchievedMonth",
                table: "JobSeekerCourses",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "AchievedYear",
                table: "JobSeekerCourses",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Grade",
                table: "JobSeekerCourses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Kind",
                table: "JobSeekerCourses",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateTable(
                name: "JobSeekerExperiences",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobSeekerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Responsibilities = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobSeekerExperiences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobTitleCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobTitleCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobTitleOptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobTitleOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobTitleOptions_JobTitleCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "JobTitleCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobSeekerExperiences_JobSeekerId",
                table: "JobSeekerExperiences",
                column: "JobSeekerId");

            migrationBuilder.CreateIndex(
                name: "IX_JobTitleCategories_Name",
                table: "JobTitleCategories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobTitleOptions_CategoryId",
                table: "JobTitleOptions",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_JobTitleOptions_CategoryId_Name",
                table: "JobTitleOptions",
                columns: new[] { "CategoryId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobSeekerExperiences");

            migrationBuilder.DropTable(
                name: "JobTitleOptions");

            migrationBuilder.DropTable(
                name: "JobTitleCategories");

            migrationBuilder.DropColumn(
                name: "BasicEducationStage",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "EducationLevel",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "FacultyName",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "GraduationYear",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "IntermediateEducationTrack",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "PostIntermediateDetail",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "PostIntermediateType",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "Specialization",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "University",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "AchievedMonth",
                table: "JobSeekerCourses");

            migrationBuilder.DropColumn(
                name: "AchievedYear",
                table: "JobSeekerCourses");

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "JobSeekerCourses");

            migrationBuilder.DropColumn(
                name: "Kind",
                table: "JobSeekerCourses");
        }
    }
}
