using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class OfficeRoleTemplatesRefundsDataEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TemplateCodesCsv",
                table: "OfficeStaffInvites",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "EnteredByOfficeId",
                table: "JobSeekerProfiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EnteredByUserId",
                table: "JobSeekerProfiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AppliedByUserId",
                table: "JobApplications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClosedAt",
                table: "CommercialAds",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AdvertisementRefunds",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OfficeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<byte>(type: "tinyint", nullable: false),
                    PaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Percent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    RefundedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RefundedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReceiptStorageKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ReceiptOriginalFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ReceiptContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdvertisementRefunds", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataEntryActivities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OfficeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobSeekerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataEntryActivities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StaffRoleAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserOfficeMembershipId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TemplateCode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffRoleAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaffRoleAssignments_UserOfficeMemberships_UserOfficeMembershipId",
                        column: x => x.UserOfficeMembershipId,
                        principalTable: "UserOfficeMemberships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobSeekerProfiles_EnteredByOfficeId",
                table: "JobSeekerProfiles",
                column: "EnteredByOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_AdvertisementRefunds_Kind_AdvertisementId",
                table: "AdvertisementRefunds",
                columns: new[] { "Kind", "AdvertisementId" });

            migrationBuilder.CreateIndex(
                name: "IX_AdvertisementRefunds_Kind_PaymentId",
                table: "AdvertisementRefunds",
                columns: new[] { "Kind", "PaymentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdvertisementRefunds_OfficeId_RefundedAt",
                table: "AdvertisementRefunds",
                columns: new[] { "OfficeId", "RefundedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_DataEntryActivities_JobSeekerId_At",
                table: "DataEntryActivities",
                columns: new[] { "JobSeekerId", "At" });

            migrationBuilder.CreateIndex(
                name: "IX_DataEntryActivities_OfficeId_At",
                table: "DataEntryActivities",
                columns: new[] { "OfficeId", "At" });

            migrationBuilder.CreateIndex(
                name: "IX_StaffRoleAssignments_UserOfficeMembershipId_TemplateCode",
                table: "StaffRoleAssignments",
                columns: new[] { "UserOfficeMembershipId", "TemplateCode" },
                unique: true);

            // Confirmed 2026-12-08 (product owner): the temporary full-access roles become
            // OfficeStaff + the nearest template — مشاهد (2) → أبونا, حسابات مالية (3) → المحاسب,
            // مسؤول توظيف (4) → مسئول الإعلانات الوظيفية + مسئول مراجعة طالبي العمل. Pending
            // invites the same way. The unused advertisementpayments.refund code is gone from the
            // catalogue, so any grant of it is removed. Wrapped in EXEC so the idempotent deploy
            // script compiles on any database state.
            migrationBuilder.Sql(@"EXEC(N'
INSERT INTO StaffRoleAssignments (Id, UserOfficeMembershipId, TemplateCode, IsActive, CreationDate)
SELECT NEWID(), m.Id, t.TemplateCode, 1, SYSUTCDATETIME()
FROM UserOfficeMemberships m
JOIN (VALUES
    (CAST(2 AS tinyint), N''Father''),
    (CAST(3 AS tinyint), N''Accountant''),
    (CAST(4 AS tinyint), N''JobAdsOfficer''),
    (CAST(4 AS tinyint), N''JobSeekersReviewer'')
) AS t(Role, TemplateCode) ON t.Role = m.Role
WHERE NOT EXISTS (SELECT 1 FROM StaffRoleAssignments a WHERE a.UserOfficeMembershipId = m.Id AND a.TemplateCode = t.TemplateCode);

UPDATE UserOfficeMemberships SET Role = 1 WHERE Role IN (2, 3, 4);

UPDATE OfficeStaffInvites SET
    TemplateCodesCsv = CASE Role WHEN 2 THEN N''Father'' WHEN 3 THEN N''Accountant'' ELSE N''JobAdsOfficer,JobSeekersReviewer'' END,
    Role = 1
WHERE Role IN (2, 3, 4);

DELETE FROM StaffPermissionGrants WHERE PermissionCode = N''advertisementpayments.refund'';
')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdvertisementRefunds");

            migrationBuilder.DropTable(
                name: "DataEntryActivities");

            migrationBuilder.DropTable(
                name: "StaffRoleAssignments");

            migrationBuilder.DropIndex(
                name: "IX_JobSeekerProfiles_EnteredByOfficeId",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "TemplateCodesCsv",
                table: "OfficeStaffInvites");

            migrationBuilder.DropColumn(
                name: "EnteredByOfficeId",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "EnteredByUserId",
                table: "JobSeekerProfiles");

            migrationBuilder.DropColumn(
                name: "AppliedByUserId",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "ClosedAt",
                table: "CommercialAds");
        }
    }
}
