using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MergeJobTitleCategoryIntoJobCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobTitleOptions_JobTitleCategories_CategoryId",
                table: "JobTitleOptions");

            // Existing rows point at the old JobTitleCategories ids, which don't exist in
            // JobCategories — wipe and let DbInitializer reseed them against the real JobCategory
            // ids on next startup (pure reference/lookup data, safely re-creatable).
            migrationBuilder.Sql(@"EXEC(N'DELETE FROM JobTitleOptions')");

            migrationBuilder.DropTable(
                name: "JobTitleCategories");

            migrationBuilder.AddForeignKey(
                name: "FK_JobTitleOptions_JobCategories_CategoryId",
                table: "JobTitleOptions",
                column: "CategoryId",
                principalTable: "JobCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobTitleOptions_JobCategories_CategoryId",
                table: "JobTitleOptions");

            migrationBuilder.CreateTable(
                name: "JobTitleCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobTitleCategories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobTitleCategories_Name",
                table: "JobTitleCategories",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_JobTitleOptions_JobTitleCategories_CategoryId",
                table: "JobTitleOptions",
                column: "CategoryId",
                principalTable: "JobTitleCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
