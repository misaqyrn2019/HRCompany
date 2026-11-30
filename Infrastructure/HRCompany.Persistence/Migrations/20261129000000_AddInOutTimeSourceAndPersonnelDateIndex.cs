using HRCompany.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HRCompany.Persistence.Migrations
{
    [DbContext(typeof(HRCompanyDbContext))]
    [Migration("20261129000000_AddInOutTimeSourceAndPersonnelDateIndex")]
    public partial class AddInOutTimeSourceAndPersonnelDateIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "InOutTime",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InOutTime_IdPersonnel_DateTime",
                table: "InOutTime",
                columns: new[] { "IdPersonnel", "DateTime" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InOutTime_IdPersonnel_DateTime",
                table: "InOutTime");

            migrationBuilder.DropColumn(
                name: "Source",
                table: "InOutTime");
        }
    }
}
