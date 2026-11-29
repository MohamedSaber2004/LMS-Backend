using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOnboardingQuestionAudience : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Audience",
                table: "OnboardingQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_OnboardingQuestions_Audience_IsActive",
                table: "OnboardingQuestions",
                columns: new[] { "Audience", "IsActive" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OnboardingQuestions_Audience_IsActive",
                table: "OnboardingQuestions");

            migrationBuilder.DropColumn(
                name: "Audience",
                table: "OnboardingQuestions");
        }
    }
}
