using HRCompany.Application.Contracts.Repositories;
using HRCompany.Domain.Models;
using HRCompany.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Persistence.Repositories
{
    public class InOutTimeRepository : GenericRepository<InOutTime>, IInOutTimeRepository
    {
        private const int DuplicateWindowSeconds = 30;
        private static readonly DateTime SqlDateTimeMinimum = new(1753, 1, 1);
        private readonly HRCompanyDbContext _context;

        public InOutTimeRepository(HRCompanyDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<InOutTime> Add(InOutTime inOutTime)
        {
            if (!inOutTime.IdPersonnel.HasValue)
                throw new InvalidOperationException("پرسنل برای ثبت تردد مشخص نشده است.");

            await using var transaction = _context.Database.CurrentTransaction == null
                ? await _context.Database.BeginTransactionAsync()
                : null;
            await AcquirePersonnelLock(inOutTime.IdPersonnel.Value);

            var personnel = await _context.Personnel
                .Include(x => x.IdUserRuleNavigation)
                .SingleOrDefaultAsync(x => x.Id == inOutTime.IdPersonnel.Value);

            if (personnel == null || (inOutTime.Source != "Admin" && personnel.Enable != true))
                throw new InvalidOperationException("پرسنل وجود ندارد یا غیرفعال است.");

            var now = DateTime.Now;
            var adminCorrection = inOutTime.Source == "Admin";
            if (!adminCorrection)
            {
                var lastTime = await _context.InOutTimes
                    .Where(x => x.IdPersonnel == personnel.Id && x.DateTime != null)
                    .MaxAsync(x => (DateTime?)x.DateTime);

                if (lastTime.HasValue && now <= lastTime.Value)
                    throw new InvalidOperationException("زمان ثبت از آخرین تردد این پرسنل قدیمی‌تر است.");
                if (lastTime.HasValue && (now - lastTime.Value).TotalSeconds < DuplicateWindowSeconds)
                    throw new InvalidOperationException("ثبت تردد تکراری در فاصله کمتر از ۳۰ ثانیه مجاز نیست.");
                inOutTime.DateTime = now;
                inOutTime.Source = "Web";
            }
            else
            {
                if (!inOutTime.DateTime.HasValue || inOutTime.DateTime.Value < SqlDateTimeMinimum || inOutTime.DateTime.Value > now)
                    throw new InvalidOperationException("زمان اصلاح باید مشخص و در گذشته یا اکنون باشد.");
                await EnsureNoDuplicate(personnel.Id, inOutTime.DateTime.Value);
            }
            _context.InOutTimes.Add(inOutTime);
            await _context.SaveChangesAsync();

            var records = await GetAllForPersonnel(personnel.Id);
            AttendanceTypeCalculator.Recalculate(records, personnel.IdUserRuleNavigation);
            await _context.SaveChangesAsync();
            if (transaction != null)
                await transaction.CommitAsync();
            return inOutTime;
        }

        public async Task Delete(InOutTime inOutTime)
        {
            var existing = await _context.InOutTimes.AsNoTracking()
                .SingleOrDefaultAsync(x => x.Id == inOutTime.Id);
            if (existing == null)
                throw new KeyNotFoundException("رکورد تردد پیدا نشد.");

            var personnelId = existing.IdPersonnel;
            await using var transaction = await _context.Database.BeginTransactionAsync();
            if (personnelId.HasValue)
                await AcquirePersonnelLock(personnelId.Value);

            var tracked = await _context.InOutTimes.FindAsync(inOutTime.Id);
            if (tracked == null)
                throw new KeyNotFoundException("رکورد تردد پیدا نشد.");

            _context.InOutTimes.Remove(tracked);
            await _context.SaveChangesAsync();
            if (personnelId.HasValue)
            {
                var person = await _context.Personnel
                    .Include(x => x.IdUserRuleNavigation)
                    .SingleOrDefaultAsync(x => x.Id == personnelId.Value);
                if (person != null)
                    AttendanceTypeCalculator.Recalculate(await GetAllForPersonnel(personnelId.Value), person.IdUserRuleNavigation);
                await _context.SaveChangesAsync();
            }
            await transaction.CommitAsync();
        }

        public new async Task<bool> Exist(int Id) =>
            await _context.InOutTimes.AnyAsync(x => x.Id == Id);

        public new async Task<List<InOutTime>> GetAll()
        {
            var records = await QueryWithShift().OrderBy(x => x.DateTime).ThenBy(x => x.Id).ToListAsync();
            RecalculateByPersonnel(records);
            return records;
        }

        public async Task<List<InOutTime>> GetWorkdays(DateTime from, DateTime to, int? personnelId)
        {
            var endExclusive = to.Date.AddDays(2);
            var query = QueryWithShift().Where(x => x.DateTime >= from.Date && x.DateTime < endExclusive);
            if (personnelId.HasValue)
                query = query.Where(x => x.IdPersonnel == personnelId);

            var records = await query.OrderBy(x => x.DateTime).ThenBy(x => x.Id).ToListAsync();
            records = records.Where(record =>
            {
                var workDate = AttendanceTypeCalculator.GetWorkDate(record.DateTime!.Value, record.IdPersonnelNavigation?.IdUserRuleNavigation);
                return workDate >= from.Date && workDate <= to.Date;
            }).ToList();
            RecalculateByPersonnel(records);
            return records;
        }

        private IQueryable<InOutTime> QueryWithShift() =>
            _context.InOutTimes.AsNoTracking()
                .Include(x => x.IdPersonnelNavigation)
                .ThenInclude(x => x!.IdUserRuleNavigation);

        private static void RecalculateByPersonnel(List<InOutTime> records)
        {
            foreach (var group in records.Where(x => x.IdPersonnel.HasValue)
                         .GroupBy(x => x.IdPersonnel))
                AttendanceTypeCalculator.Recalculate(group, group.First().IdPersonnelNavigation?.IdUserRuleNavigation);
        }

        public async Task<InOutTime> GetDetail(long Id)
        {
            var record = await QueryWithShift().SingleOrDefaultAsync(x => x.Id == Id);
            if (record?.DateTime is not DateTime dateTime || !record.IdPersonnel.HasValue)
                return record;

            var workDate = AttendanceTypeCalculator.GetWorkDate(dateTime, record.IdPersonnelNavigation?.IdUserRuleNavigation);
            var records = await GetWorkdays(workDate, workDate, record.IdPersonnel);
            return records.SingleOrDefault(x => x.Id == Id);
        }

        public async Task<List<InOutTime>> GetPersonnelWithDate(DateTime StartDate, DateTime EndDate, int IdPersonnel, string UserName)
        {
            var personnel = await _context.Personnel
                .Include(x => x.IdUserRuleNavigation)
                .SingleOrDefaultAsync(x => x.Id == IdPersonnel ||
                    (!string.IsNullOrEmpty(UserName) && x.UserName == UserName));
            if (personnel == null)
                return new List<InOutTime>();

            var records = await QueryWithShift().Where(x => x.IdPersonnel == personnel.Id).ToListAsync();
            AttendanceTypeCalculator.Recalculate(records, personnel.IdUserRuleNavigation);
            return records.Where(x => x.DateTime >= StartDate && x.DateTime <= EndDate).ToList();
        }

        public async Task<InOutTime> Update(InOutTime inOutTime)
        {
            if (!inOutTime.IdPersonnel.HasValue || !inOutTime.DateTime.HasValue)
                throw new InvalidOperationException("پرسنل و زمان تردد الزامی است.");
            if (inOutTime.DateTime.Value < SqlDateTimeMinimum || inOutTime.DateTime.Value > DateTime.Now)
                throw new InvalidOperationException("زمان تردد باید پس از سال ۱۷۵۳ و در گذشته یا اکنون باشد.");

            var existing = await _context.InOutTimes.AsNoTracking()
                .SingleOrDefaultAsync(x => x.Id == inOutTime.Id);
            if (existing == null)
                throw new KeyNotFoundException("رکورد تردد پیدا نشد.");
            if (existing.IdPersonnel != inOutTime.IdPersonnel)
                throw new InvalidOperationException("تغییر پرسنل یک تردد موجود مجاز نیست.");

            var personnelIds = existing.IdPersonnel.HasValue
                ? new[] { existing.IdPersonnel.Value }
                : Array.Empty<int>();
            await using var transaction = await _context.Database.BeginTransactionAsync();
            foreach (var personnelId in personnelIds)
                await AcquirePersonnelLock(personnelId);

            var tracked = await _context.InOutTimes.FindAsync(inOutTime.Id);
            if (tracked == null)
                throw new KeyNotFoundException("رکورد تردد پیدا نشد.");

            await EnsureNoDuplicate(inOutTime.IdPersonnel.Value, inOutTime.DateTime.Value, tracked.Id);
            tracked.IdPersonnel = inOutTime.IdPersonnel;
            tracked.DateTime = inOutTime.DateTime;
            tracked.Source = "Admin";
            await _context.SaveChangesAsync();

            foreach (var personnelId in personnelIds)
            {
                var person = await _context.Personnel
                    .Include(x => x.IdUserRuleNavigation)
                    .SingleOrDefaultAsync(x => x.Id == personnelId);
                if (person != null)
                    AttendanceTypeCalculator.Recalculate(await GetAllForPersonnel(personnelId), person.IdUserRuleNavigation);
            }
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return tracked;
        }

        private async Task<List<InOutTime>> GetAllForPersonnel(int idPersonnel) =>
            await _context.InOutTimes.Where(x => x.IdPersonnel == idPersonnel)
                .OrderBy(x => x.DateTime).ThenBy(x => x.Id).ToListAsync();

        private async Task EnsureNoDuplicate(int personnelId, DateTime time, long? exceptId = null)
        {
            var start = time.AddSeconds(-DuplicateWindowSeconds);
            var end = time.AddSeconds(DuplicateWindowSeconds);
            var duplicate = await _context.InOutTimes.AnyAsync(x => x.IdPersonnel == personnelId &&
                (!exceptId.HasValue || x.Id != exceptId.Value) && x.DateTime > start && x.DateTime < end);
            if (duplicate)
                throw new InvalidOperationException("تردد دیگری در فاصله کمتر از ۳۰ ثانیه از این زمان وجود دارد.");
        }

        private Task AcquirePersonnelLock(int idPersonnel) =>
            TransactionLocks.AcquireAsync(_context, $"HRCompany:InOutTime:{idPersonnel}");
    }
}