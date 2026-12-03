using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PerOfficeDocumentReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DocumentOfficeReviews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OfficeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReviewStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReviewedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentOfficeReviews", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentOfficeReviews_DocumentId_OfficeId",
                table: "DocumentOfficeReviews",
                columns: new[] { "DocumentId", "OfficeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentOfficeReviews_OfficeId",
                table: "DocumentOfficeReviews",
                column: "OfficeId");

            // Backfill: until now one decision applied to EVERY office the owner applied to, so copy
            // each existing Approved/Rejected decision to each of those offices — nothing any office
            // sees today changes; only decisions made from here on are per office.
            migrationBuilder.Sql(@"EXEC(N'
INSERT INTO DocumentOfficeReviews (Id, DocumentId, OfficeId, ReviewStatus, RejectionReason, ReviewedBy, ReviewedAt, CreationDate, IsActive)
SELECT NEWID(), d.Id, a.OfficeId, d.ReviewStatus, d.RejectionReason, d.ReviewedBy, d.ReviewedAt, SYSUTCDATETIME(), 1
FROM JobSeekerDocuments d
JOIN JobSeekerOfficeApplications a ON a.JobSeekerId = d.JobSeekerId
WHERE d.ReviewStatus <> 0;

INSERT INTO DocumentOfficeReviews (Id, DocumentId, OfficeId, ReviewStatus, RejectionReason, ReviewedBy, ReviewedAt, CreationDate, IsActive)
SELECT NEWID(), d.Id, a.OfficeId, d.ReviewStatus, d.RejectionReason, d.ReviewedBy, d.ReviewedAt, SYSUTCDATETIME(), 1
FROM EmployerDocuments d
JOIN EmployerOfficeApplications a ON a.EmployerId = d.EmployerId
WHERE d.ReviewStatus <> 0;')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentOfficeReviews");
        }
    }
}
