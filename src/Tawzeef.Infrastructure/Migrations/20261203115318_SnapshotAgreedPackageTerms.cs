using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SnapshotAgreedPackageTerms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PackageCurrency",
                table: "JobAdvertisements",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PackageDurationDays",
                table: "JobAdvertisements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PackagePrice",
                table: "JobAdvertisements",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackageCurrency",
                table: "CommercialAds",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PackageDurationDays",
                table: "CommercialAds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PackageLevel",
                table: "CommercialAds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PackagePrice",
                table: "CommercialAds",
                type: "decimal(18,2)",
                nullable: true);

            // Backfill (2026-12-03): every existing ad keeps the terms it has today — the package's
            // current values, or, where a payment already exists, exactly what was paid.
            migrationBuilder.Sql(@"EXEC(N'
UPDATE j SET PackagePrice = p.Price, PackageCurrency = p.Currency, PackageDurationDays = p.DurationDays
FROM JobAdvertisements j JOIN JobAdvertisementPackages p ON p.Id = j.JobAdvertisementPackageId;

UPDATE j SET PackagePrice = pay.Amount, PackageCurrency = pay.Currency
FROM JobAdvertisements j JOIN AdvertisementPayments pay ON pay.JobAdvertisementId = j.Id;

UPDATE c SET PackagePrice = p.Price, PackageCurrency = p.Currency, PackageDurationDays = p.DurationDays, PackageLevel = p.Level
FROM CommercialAds c JOIN CommercialAdPackages p ON p.Id = c.CommercialAdPackageId;

UPDATE c SET PackagePrice = pay.Amount, PackageCurrency = pay.Currency, PackageLevel = ISNULL(c.PlacementLevel, c.PackageLevel)
FROM CommercialAds c JOIN CommercialAdPayments pay ON pay.CommercialAdId = c.Id;')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PackageCurrency",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "PackageDurationDays",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "PackagePrice",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "PackageCurrency",
                table: "CommercialAds");

            migrationBuilder.DropColumn(
                name: "PackageDurationDays",
                table: "CommercialAds");

            migrationBuilder.DropColumn(
                name: "PackageLevel",
                table: "CommercialAds");

            migrationBuilder.DropColumn(
                name: "PackagePrice",
                table: "CommercialAds");
        }
    }
}
