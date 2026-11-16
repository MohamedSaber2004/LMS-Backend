using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLearnerPackageSessionCredits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RemainingSessions",
                table: "LearnerPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalSessions",
                table: "LearnerPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(
                "UPDATE LearnerPackages SET " +
                "RemainingSessions = CAST(ROUND(RemainingHours * 2, 0) AS INT), " +
                "TotalSessions = CAST(ROUND(TotalHours * 2, 0) AS INT);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RemainingSessions",
                table: "LearnerPackages");

            migrationBuilder.DropColumn(
                name: "TotalSessions",
                table: "LearnerPackages");
        }
    }
}
