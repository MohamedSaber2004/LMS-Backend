using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLearnerSubscriptionCategorySnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                table: "LearnerSubscriptions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE ls " +
                "SET ls.CategoryId = sp.CategoryId " +
                "FROM LearnerSubscriptions AS ls " +
                "INNER JOIN SubscriptionPlans AS sp ON sp.Id = ls.PlanId " +
                "WHERE ls.CategoryId IS NULL AND sp.CategoryId IS NOT NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_LearnerSubscriptions_CategoryId",
                table: "LearnerSubscriptions",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_LearnerSubscriptions_CourseCategories_CategoryId",
                table: "LearnerSubscriptions",
                column: "CategoryId",
                principalTable: "CourseCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LearnerSubscriptions_CourseCategories_CategoryId",
                table: "LearnerSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_LearnerSubscriptions_CategoryId",
                table: "LearnerSubscriptions");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "LearnerSubscriptions");
        }
    }
}
