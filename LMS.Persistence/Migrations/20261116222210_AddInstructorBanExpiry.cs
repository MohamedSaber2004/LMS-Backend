using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInstructorBanExpiry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "BannedUntil",
                table: "Instructors",
                type: "datetime2",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE Instructors SET BannedUntil = DATEADD(HOUR, 48, BannedAt) WHERE BannedAt IS NOT NULL AND BannedUntil IS NULL;");

            migrationBuilder.CreateTable(
                name: "InstructorBanPolicies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AutoBanEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DurationHours = table.Column<int>(type: "int", nullable: false, defaultValue: 48),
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
                    table.PrimaryKey("PK_InstructorBanPolicies", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_BannedUntil",
                table: "Instructors",
                column: "BannedUntil");

            migrationBuilder.CreateIndex(
                name: "IX_InstructorBanPolicies_IsDeleted",
                table: "InstructorBanPolicies",
                column: "IsDeleted");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstructorBanPolicies");

            migrationBuilder.DropIndex(
                name: "IX_Instructors_BannedUntil",
                table: "Instructors");

            migrationBuilder.DropColumn(
                name: "BannedUntil",
                table: "Instructors");
        }
    }
}
