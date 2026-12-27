using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPackageTierInstructors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PackageTierId",
                table: "LearnerPackages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PackageTierInstructors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PackageTierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InstructorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_PackageTierInstructors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackageTierInstructors_Instructors_InstructorId",
                        column: x => x.InstructorId,
                        principalTable: "Instructors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PackageTierInstructors_PackageTiers_PackageTierId",
                        column: x => x.PackageTierId,
                        principalTable: "PackageTiers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LearnerPackages_PackageTierId",
                table: "LearnerPackages",
                column: "PackageTierId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageTierInstructors_InstructorId",
                table: "PackageTierInstructors",
                column: "InstructorId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageTierInstructors_IsDeleted",
                table: "PackageTierInstructors",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_PackageTierInstructors_PackageTierId_InstructorId",
                table: "PackageTierInstructors",
                columns: new[] { "PackageTierId", "InstructorId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.AddForeignKey(
                name: "FK_LearnerPackages_PackageTiers_PackageTierId",
                table: "LearnerPackages",
                column: "PackageTierId",
                principalTable: "PackageTiers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LearnerPackages_PackageTiers_PackageTierId",
                table: "LearnerPackages");

            migrationBuilder.DropTable(
                name: "PackageTierInstructors");

            migrationBuilder.DropIndex(
                name: "IX_LearnerPackages_PackageTierId",
                table: "LearnerPackages");

            migrationBuilder.DropColumn(
                name: "PackageTierId",
                table: "LearnerPackages");
        }
    }
}
