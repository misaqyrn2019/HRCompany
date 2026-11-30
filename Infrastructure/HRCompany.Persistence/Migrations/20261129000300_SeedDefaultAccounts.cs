using HRCompany.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HRCompany.Persistence.Migrations
{
    [DbContext(typeof(HRCompanyDbContext))]
    [Migration("20261129000300_SeedDefaultAccounts")]
    public partial class SeedDefaultAccounts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DECLARE @AdminRuleId int = (SELECT TOP (1) [Id] FROM [UserRule] WHERE [RuleName] = N'Admin' ORDER BY [Id]);

IF NOT EXISTS (SELECT 1 FROM [Personnel] WHERE [UserName] = N'admin.default')
BEGIN
    INSERT INTO [Personnel] ([Name], [Family], [UserName], [Password], [Enable], [IsAdmin], [IdUserRule], [CreatedAt])
    VALUES (N'مدیر', N'سامانه', N'admin.default', N'E97B1C97B427F6BF1FD11E5FF4CB78D2', 1, 1, @AdminRuleId, GETDATE());
END;

IF NOT EXISTS (SELECT 1 FROM [Personnel] WHERE [UserName] = N'staff.default')
BEGIN
    INSERT INTO [Personnel] ([Name], [Family], [UserName], [Password], [Enable], [IsAdmin], [CreatedAt])
    VALUES (N'کاربر', N'آزمایشی', N'staff.default', N'F7E0EE3F06CC2F36BDF5D4716AEC33EB', 1, 0, GETDATE());
END;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE FROM [Personnel]
WHERE [UserName] = N'admin.default'
  AND [Password] = N'E97B1C97B427F6BF1FD11E5FF4CB78D2'
  AND NOT EXISTS (SELECT 1 FROM [InOutTime] WHERE [IdPersonnel] = [Personnel].[Id])
  AND NOT EXISTS (SELECT 1 FROM [LeaveRequest] WHERE [IdPersonnel] = [Personnel].[Id])
  AND NOT EXISTS (SELECT 1 FROM [LeaveRequestApproval] WHERE [ApproverId] = [Personnel].[Id])
  AND NOT EXISTS (SELECT 1 FROM [RefreshTokens] WHERE [UserId] = [Personnel].[Id]);

DELETE FROM [Personnel]
WHERE [UserName] = N'staff.default'
  AND [Password] = N'F7E0EE3F06CC2F36BDF5D4716AEC33EB'
  AND NOT EXISTS (SELECT 1 FROM [InOutTime] WHERE [IdPersonnel] = [Personnel].[Id])
  AND NOT EXISTS (SELECT 1 FROM [LeaveRequest] WHERE [IdPersonnel] = [Personnel].[Id])
  AND NOT EXISTS (SELECT 1 FROM [LeaveRequestApproval] WHERE [ApproverId] = [Personnel].[Id])
  AND NOT EXISTS (SELECT 1 FROM [RefreshTokens] WHERE [UserId] = [Personnel].[Id]);");
        }
    }
}
