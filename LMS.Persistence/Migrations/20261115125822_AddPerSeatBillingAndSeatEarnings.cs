using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPerSeatBillingAndSeatEarnings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SessionBookingId",
                table: "TeacherWalletTransactions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPaid",
                table: "SessionBookings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaidAtUtc",
                table: "SessionBookings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeacherWalletTransactions_SessionBookingId",
                table: "TeacherWalletTransactions",
                column: "SessionBookingId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherWalletTransactions_SessionBookings_SessionBookingId",
                table: "TeacherWalletTransactions",
                column: "SessionBookingId",
                principalTable: "SessionBookings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql(@"
UPDATE b
SET b.IsPaid = 1,
    b.PaidAtUtc = s.PaidAtUtc
FROM SessionBookings b
INNER JOIN Sessions s ON s.Id = b.SessionId
WHERE s.IsPaid = 1
  AND s.IsTrial = 0;");

            migrationBuilder.Sql(@"
UPDATE t
SET t.SessionBookingId = b.Id
FROM TeacherWalletTransactions t
INNER JOIN SessionBookings b ON b.SessionId = t.SessionId
WHERE t.SessionBookingId IS NULL
  AND t.SessionId IS NOT NULL
  AND (SELECT COUNT(*) FROM SessionBookings other WHERE other.SessionId = t.SessionId) = 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherWalletTransactions_SessionBookings_SessionBookingId",
                table: "TeacherWalletTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TeacherWalletTransactions_SessionBookingId",
                table: "TeacherWalletTransactions");

            migrationBuilder.DropColumn(
                name: "SessionBookingId",
                table: "TeacherWalletTransactions");

            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "SessionBookings");

            migrationBuilder.DropColumn(
                name: "PaidAtUtc",
                table: "SessionBookings");
        }
    }
}
