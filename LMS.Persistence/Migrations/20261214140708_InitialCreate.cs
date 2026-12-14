using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SessionReviews_SessionId",
                table: "SessionReviews");

            migrationBuilder.CreateIndex(
                name: "IX_SessionReviews_SessionId_LearnerId",
                table: "SessionReviews",
                columns: new[] { "SessionId", "LearnerId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SessionReviews_SessionId_LearnerId",
                table: "SessionReviews");

            migrationBuilder.CreateIndex(
                name: "IX_SessionReviews_SessionId",
                table: "SessionReviews",
                column: "SessionId",
                unique: true);
        }
    }
}
