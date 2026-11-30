using Microsoft.EntityFrameworkCore;

namespace HRCompany.Persistence;

public static class TransactionLocks
{
    public static Task AcquireAsync(HRCompanyDbContext db, string resource) =>
        db.Database.ExecuteSqlInterpolatedAsync($@"
DECLARE @lockResult int;
EXEC @lockResult = sp_getapplock @Resource = {resource}, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;
IF @lockResult < 0 THROW 51000, 'Could not acquire the requested transaction lock.', 1;");
}
