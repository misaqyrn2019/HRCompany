using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRCompany.Persistence.Migrations
{
    public partial class AddPersonnelWorkflow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManagerId",
                table: "Personnel",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LeavePolicies",
                columns: table => new
                {
                    MonthStart = table.Column<DateTime>(type: "date", nullable: false),
                    MonthlyLeaveMinutes = table.Column<int>(type: "int", nullable: false),
                    OvertimeLimitMinutes = table.Column<int>(type: "int", nullable: false),
                    FlexMinutes = table.Column<int>(type: "int", nullable: false),
                    DailyWorkMinutes = table.Column<int>(type: "int", nullable: false),
                    WednesdayWorkMinutes = table.Column<int>(type: "int", nullable: false),
                    MonthlyRegularMinutes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeavePolicies", x => x.MonthStart);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonnelId = table.Column<int>(type: "int", nullable: false),
                    ManagerId = table.Column<int>(type: "int", nullable: false),
                    AdminReviewerId = table.Column<int>(type: "int", nullable: true),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    WorkDate = table.Column<DateTime>(type: "date", nullable: false),
                    StartAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Minutes = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ManagerReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdminReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManagerDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AdminDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowRequests_Personnel_AdminReviewerId",
                        column: x => x.AdminReviewerId,
                        principalTable: "Personnel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowRequests_Personnel_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "Personnel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowRequests_Personnel_PersonnelId",
                        column: x => x.PersonnelId,
                        principalTable: "Personnel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personnel_ManagerId",
                table: "Personnel",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowRequests_AdminReviewerId",
                table: "WorkflowRequests",
                column: "AdminReviewerId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowRequests_ManagerId",
                table: "WorkflowRequests",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowRequests_PersonnelId_Status",
                table: "WorkflowRequests",
                columns: new[] { "PersonnelId", "Status" });

            migrationBuilder.AddForeignKey(
                name: "FK_Personnel_Personnel_ManagerId",
                table: "Personnel",
                column: "ManagerId",
                principalTable: "Personnel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personnel_Personnel_ManagerId",
                table: "Personnel");

            migrationBuilder.DropTable(
                name: "LeavePolicies");

            migrationBuilder.DropTable(
                name: "WorkflowRequests");

            migrationBuilder.DropIndex(
                name: "IX_Personnel_ManagerId",
                table: "Personnel");

            migrationBuilder.DropColumn(
                name: "ManagerId",
                table: "Personnel");
        }
    }
}
