using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseFreeTrialAndDropLessonFreeDemo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFreeDemo",
                table: "Lessons");

            migrationBuilder.AddColumn<bool>(
                name: "IsFreeTrialEnabled",
                table: "Courses",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFreeTrialEnabled",
                table: "Courses");

            migrationBuilder.AddColumn<bool>(
                name: "IsFreeDemo",
                table: "Lessons",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
