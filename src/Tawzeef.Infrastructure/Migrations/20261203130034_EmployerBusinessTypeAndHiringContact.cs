using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EmployerBusinessTypeAndHiringContact : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "BusinessType",
                table: "Employers",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "HiringContactEmail",
                table: "Employers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HiringContactName",
                table: "Employers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HiringContactPhone",
                table: "Employers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "Employers",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BusinessType",
                table: "Employers");

            migrationBuilder.DropColumn(
                name: "HiringContactEmail",
                table: "Employers");

            migrationBuilder.DropColumn(
                name: "HiringContactName",
                table: "Employers");

            migrationBuilder.DropColumn(
                name: "HiringContactPhone",
                table: "Employers");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "Employers");
        }
    }
}
