using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceOfficeStaffInviteMobileWithToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Existing rows (dev/test data only — nothing else ever references OfficeStaffInvite.Id)
            // can't get a meaningful InviteToken retroactively, and a shared default would collide
            // on the new unique index. Clearing the table is safe: it's just the invite audit trail,
            // never the resulting ApplicationUser/UserOfficeMembership rows an acceptance already created.
            migrationBuilder.Sql(@"EXEC(N'DELETE FROM [OfficeStaffInvites];')");

            migrationBuilder.DropIndex(
                name: "IX_OfficeStaffInvites_MobileNumber",
                table: "OfficeStaffInvites");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                table: "OfficeStaffInvites");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAt",
                table: "OfficeStaffInvites",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "InviteToken",
                table: "OfficeStaffInvites",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_OfficeStaffInvites_Email",
                table: "OfficeStaffInvites",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_OfficeStaffInvites_InviteToken",
                table: "OfficeStaffInvites",
                column: "InviteToken",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OfficeStaffInvites_Email",
                table: "OfficeStaffInvites");

            migrationBuilder.DropIndex(
                name: "IX_OfficeStaffInvites_InviteToken",
                table: "OfficeStaffInvites");

            migrationBuilder.DropColumn(
                name: "ExpiresAt",
                table: "OfficeStaffInvites");

            migrationBuilder.DropColumn(
                name: "InviteToken",
                table: "OfficeStaffInvites");

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                table: "OfficeStaffInvites",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_OfficeStaffInvites_MobileNumber",
                table: "OfficeStaffInvites",
                column: "MobileNumber");
        }
    }
}
