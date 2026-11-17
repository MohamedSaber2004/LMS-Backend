using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DropPackageTierFullAndHalfSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalFullSessions",
                table: "PackageTiers");

            migrationBuilder.DropColumn(
                name: "TotalHalfSessions",
                table: "PackageTiers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TotalFullSessions",
                table: "PackageTiers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalHalfSessions",
                table: "PackageTiers",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
