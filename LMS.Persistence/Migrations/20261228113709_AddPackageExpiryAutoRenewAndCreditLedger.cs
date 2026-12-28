using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPackageExpiryAutoRenewAndCreditLedger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreditsDeducted",
                table: "SessionBookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "LearnerPackageId",
                table: "SessionBookings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AutoRenewCancelledAtUtc",
                table: "LearnerPackages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AutoRenewEnabled",
                table: "LearnerPackages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAtUtc",
                table: "LearnerPackages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsExpired",
                table: "LearnerPackages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "NextRenewalAmountSnapshot",
                table: "LearnerPackages",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextRenewalAtUtc",
                table: "LearnerPackages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PackageCreditTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LearnerPackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LearnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SessionBookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    SessionsDelta = table.Column<int>(type: "int", nullable: false),
                    HoursDelta = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    MonetaryAmountSnapshot = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    BalanceAfterSessions = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    OccurredAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageCreditTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackageCreditTransactions_LearnerPackages_LearnerPackageId",
                        column: x => x.LearnerPackageId,
                        principalTable: "LearnerPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackageCreditTransactions_Learners_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "Learners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SessionBookings_LearnerPackageId",
                table: "SessionBookings",
                column: "LearnerPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_LearnerPackages_LearnerId_IsActive_ExpiresAtUtc",
                table: "LearnerPackages",
                columns: new[] { "LearnerId", "IsActive", "ExpiresAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_PackageCreditTransactions_IsDeleted",
                table: "PackageCreditTransactions",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_PackageCreditTransactions_LearnerId_OccurredAtUtc",
                table: "PackageCreditTransactions",
                columns: new[] { "LearnerId", "OccurredAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_PackageCreditTransactions_LearnerPackageId",
                table: "PackageCreditTransactions",
                column: "LearnerPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageCreditTransactions_SessionId",
                table: "PackageCreditTransactions",
                column: "SessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_SessionBookings_LearnerPackages_LearnerPackageId",
                table: "SessionBookings",
                column: "LearnerPackageId",
                principalTable: "LearnerPackages",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionBookings_LearnerPackages_LearnerPackageId",
                table: "SessionBookings");

            migrationBuilder.DropTable(
                name: "PackageCreditTransactions");

            migrationBuilder.DropIndex(
                name: "IX_SessionBookings_LearnerPackageId",
                table: "SessionBookings");

            migrationBuilder.DropIndex(
                name: "IX_LearnerPackages_LearnerId_IsActive_ExpiresAtUtc",
                table: "LearnerPackages");

            migrationBuilder.DropColumn(
                name: "CreditsDeducted",
                table: "SessionBookings");

            migrationBuilder.DropColumn(
                name: "LearnerPackageId",
                table: "SessionBookings");

            migrationBuilder.DropColumn(
                name: "AutoRenewCancelledAtUtc",
                table: "LearnerPackages");

            migrationBuilder.DropColumn(
                name: "AutoRenewEnabled",
                table: "LearnerPackages");

            migrationBuilder.DropColumn(
                name: "ExpiresAtUtc",
                table: "LearnerPackages");

            migrationBuilder.DropColumn(
                name: "IsExpired",
                table: "LearnerPackages");

            migrationBuilder.DropColumn(
                name: "NextRenewalAmountSnapshot",
                table: "LearnerPackages");

            migrationBuilder.DropColumn(
                name: "NextRenewalAtUtc",
                table: "LearnerPackages");
        }
    }
}
