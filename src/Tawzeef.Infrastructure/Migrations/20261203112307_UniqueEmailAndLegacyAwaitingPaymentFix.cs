using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tawzeef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UniqueEmailAndLegacyAwaitingPaymentFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Confirmed 2026-12-03: registration checks "email taken" then creates the account, so two
            // simultaneous sign-ups with the same email both succeeded (Identity's EmailIndex isn't
            // unique) — after which login/reset for that email threw. Raw SQL rather than the EF model
            // so Identity's own EmailIndex stays untouched; filtered on NOT NULL so accounts without an
            // email are unaffected. The losing request now gets a clean 409 (unique violation).
            migrationBuilder.Sql(@"EXEC(N'
CREATE UNIQUE INDEX UX_AspNetUsers_NormalizedEmail
ON AspNetUsers (NormalizedEmail)
WHERE NormalizedEmail IS NOT NULL;')");

            // ApprovedAwaitingPayment is no longer produced (approval publishes immediately since
            // 2026-11-30) and no endpoint accepts it — a never-published ad left there was stuck for
            // good. Back to Draft, so the employer can edit and resubmit it.
            migrationBuilder.Sql(@"EXEC(N'
UPDATE JobAdvertisements SET Status = 0
WHERE Status = 4 AND PublishedAt IS NULL;')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"EXEC(N'DROP INDEX UX_AspNetUsers_NormalizedEmail ON AspNetUsers;')");
        }
    }
}
