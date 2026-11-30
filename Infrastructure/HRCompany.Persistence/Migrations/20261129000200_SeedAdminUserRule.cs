using HRCompany.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HRCompany.Persistence.Migrations
{
    [DbContext(typeof(HRCompanyDbContext))]
    [Migration("20261129000200_SeedAdminUserRule")]
    public partial class SeedAdminUserRule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF NOT EXISTS (SELECT 1 FROM [UserRule] WHERE [RuleName] = N'Admin') INSERT INTO [UserRule] ([RuleName]) VALUES (N'Admin');");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [UserRule] WHERE [RuleName] = N'Admin' AND NOT EXISTS (SELECT 1 FROM [Personnel] WHERE [Personnel].[IdUserRule] = [UserRule].[Id]);");
        }
    }
}
