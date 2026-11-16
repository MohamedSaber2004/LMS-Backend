using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInstructorBanAndPackageTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PackageTiers_TotalHours",
                table: "PackageTiers");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "PackageTiers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "LearnerPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "BanReason",
                table: "Instructors",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BannedAt",
                table: "Instructors",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackageTiers_Type_TotalHours",
                table: "PackageTiers",
                columns: new[] { "Type", "TotalHours" });

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_BannedAt",
                table: "Instructors",
                column: "BannedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PackageTiers_Type_TotalHours",
                table: "PackageTiers");

            migrationBuilder.DropIndex(
                name: "IX_Instructors_BannedAt",
                table: "Instructors");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "PackageTiers");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "LearnerPackages");

            migrationBuilder.DropColumn(
                name: "BanReason",
                table: "Instructors");

            migrationBuilder.DropColumn(
                name: "BannedAt",
                table: "Instructors");

            migrationBuilder.CreateIndex(
                name: "IX_PackageTiers_TotalHours",
                table: "PackageTiers",
                column: "TotalHours");
        }
    }
}
