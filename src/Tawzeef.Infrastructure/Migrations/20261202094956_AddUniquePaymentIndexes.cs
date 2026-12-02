using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniquePaymentIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_CommercialAdPayments_CommercialAdId",
                table: "CommercialAdPayments",
                column: "CommercialAdId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdvertisementPayments_JobAdvertisementId",
                table: "AdvertisementPayments",
                column: "JobAdvertisementId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CommercialAdPayments_CommercialAdId",
                table: "CommercialAdPayments");

            migrationBuilder.DropIndex(
                name: "IX_AdvertisementPayments_JobAdvertisementId",
                table: "AdvertisementPayments");
        }
    }
}
