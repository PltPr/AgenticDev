using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgenticDev.API.Migrations
{
    /// <inheritdoc />
    public partial class c : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AiTasks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProjectPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Plan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlannedCompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeveloperSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeveloperChanges = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeveloperCompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewApproved = table.Column<bool>(type: "bit", nullable: true),
                    IsBuildSuccess = table.Column<bool>(type: "bit", nullable: true),
                    ReviewSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewIssues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiTasks", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AiTasks");
        }
    }
}
