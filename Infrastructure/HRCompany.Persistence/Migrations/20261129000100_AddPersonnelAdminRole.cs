using HRCompany.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HRCompany.Persistence.Migrations
{
    [DbContext(typeof(HRCompanyDbContext))]
    [Migration("20261129000100_AddPersonnelAdminRole")]
    public partial class AddPersonnelAdminRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAdmin",
                table: "Personnel",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAdmin",
                table: "Personnel");
        }
    }
}
