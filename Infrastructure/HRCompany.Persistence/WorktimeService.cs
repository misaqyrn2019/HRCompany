using System.Globalization;
using HRCompany.Domain.Models;
using HRCompany.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Persistence;

public record DayPunch(long Id, DateTime? DateTime, bool? Type, string? Source);
public record TimeRange(DateTime Start, DateTime End);
public record Workday(DateTime WorkDate, int RequiredMinutes, int WorkedMinutes, int CreditedMinutes,
    int EarnedOvertimeMinutes, int CreditedOvertimeMinutes, int MissingMinutes, bool Complete,
    DateTime? GapStart, DateTime? GapEnd, bool CanRequestDaily, bool CanRequestHourly,
    List<DayPunch> Punches, string[] ApprovedKinds, List<TimeRange> Gaps);
public record LeaveMonth(DateTime Start, int Entitlement, int Advance, int Balance, int Net,
    int DailyLeaveCount, int HourlyLeaveMinutes);

public class WorktimeService(HRCompanyDbContext db)
{
    // A ledger day is independent of the length of the shift being excused.
    public const int LeaveDayMinutes = 480;
    public static DateTime MonthStart(DateTime date) => date.Date.AddDays(1 - new PersianCalendar().GetDayOfMonth(date));
    public static DateTime NextMonth(DateTime start) => new PersianCalendar().AddMonths(start, 1);
    static DateTime YearStart(DateTime date) => date.Date.AddDays(1 - new PersianCalendar().GetDayOfYear(date));

    static LeavePolicy Defaults(DateTime month) => new()
    {
        MonthStart = month, MonthlyLeaveMinutes = 2 * LeaveDayMinutes + 240,
        OvertimeLimitMinutes = 0, MonthlyRegularMinutes = 176 * 60,
        DailyWorkMinutes = 540, WednesdayWorkMinutes = 480, FlexMinutes = 60
    };

    public async Task<LeavePolicy> PolicyAsync(DateTime date)
    {
        var month = MonthStart(date);
        return await db.LeavePolicies.AsNoTracking().SingleOrDefaultAsync(x => x.MonthStart == month) ?? Defaults(month);
    }

    async Task<List<LeaveMonth>> LedgerAsync(int personId, DateTime date)
    {
        var year = YearStart(date);
        var end = new PersianCalendar().AddYears(year, 1);
        var employee = await db.Personnel.AsNoTracking().SingleAsync(x => x.Id == personId);
        var employedSince = employee.DateCreated ?? employee.CreatedAt;
        if (!employedSince.HasValue)
        {
            var firstPunch = await db.InOutTimes.Where(x => x.IdPersonnel == personId).MinAsync(x => x.DateTime);
            var firstRequest = await db.WorkflowRequests.Where(x => x.PersonnelId == personId).MinAsync(x => (DateTime?)x.WorkDate);
            employedSince = new[] { firstPunch, firstRequest }.Min() ?? YearStart(DateTime.Today);
        }
        var firstMonth = MonthStart(employedSince.Value);
        var from = firstMonth < year ? firstMonth : year;
        var policies = await db.LeavePolicies.AsNoTracking().Where(x => x.MonthStart >= from && x.MonthStart < end)
            .ToDictionaryAsync(x => x.MonthStart);
        var approved = await db.WorkflowRequests.AsNoTracking().Where(x => x.PersonnelId == personId &&
            x.Status == WorkflowRequestStatus.Approved && x.WorkDate >= from && x.WorkDate < end &&
            (x.Kind == WorkflowRequestKind.ExtraLeave || x.Kind == WorkflowRequestKind.DailyLeave ||
             x.Kind == WorkflowRequestKind.HourlyLeave)).ToListAsync();
        var byMonth = approved.ToLookup(x => MonthStart(x.WorkDate));
        var result = new List<LeaveMonth>();
        int running = 0;
        var calendar = new PersianCalendar();
        for (var month = from; month < end; month = NextMonth(month))
        {
            if (calendar.GetMonth(month) == 1)
                running = Math.Min(running, 9 * LeaveDayMinutes);
            var quota = month < firstMonth ? 0 : (policies.GetValueOrDefault(month) ?? Defaults(month)).MonthlyLeaveMinutes;
            var requests = byMonth[month];
            var days = requests.Count(x => x.Kind == WorkflowRequestKind.DailyLeave);
            var hours = requests.Where(x => x.Kind == WorkflowRequestKind.HourlyLeave)
                .Sum(x => (int)(x.EndAt!.Value - x.StartAt!.Value).TotalMinutes);
            var advance = requests.Where(x => x.Kind == WorkflowRequestKind.ExtraLeave).Sum(x => x.Minutes ?? 0);
            var net = quota - days * LeaveDayMinutes - hours;
            running += net;
            if (month >= year)
                result.Add(new(month, quota, advance, running, net, days, hours));
        }
        return result;
    }

    static int Available(List<LeaveMonth> ledger, DateTime month)
    {
        var current = ledger.Single(x => x.Start == month);
        // Reserve already committed future leave before adding this month's
        // borrowing authorization. Debt can take several months to repay.
        var uncommitted = ledger.Where(x => x.Start >= month)
            .Min(x => x.Balance + (x.Start == month ? 0 : x.Advance));
        return uncommitted + current.Advance;
    }

    public async Task<int> AvailableLeaveMinutesAsync(int personId, DateTime day) =>
        Available(await LedgerAsync(personId, day), MonthStart(day));

    public async Task<object> BalanceAsync(int personId, DateTime date)
    {
        var month = MonthStart(date);
        var through = NextMonth(month).AddDays(-1);
        var ledger = await LedgerAsync(personId, date);
        var item = ledger.Single(x => x.Start == month);
        var policy = await PolicyAsync(date);
        var today = DateTime.Today;
        var days = month <= today ? await DaysAsync(personId, month, through < today ? through : today) : [];
        return new
        {
            monthStart = month, monthEnd = through, yearEnd = NextMonth(ledger[^1].Start).AddDays(-1),
            monthlyLeaveMinutes = item.Entitlement, monthBalanceMinutes = item.Balance, monthNetMinutes = item.Net,
            yearBalanceMinutes = ledger[^1].Balance, advanceMinutes = item.Advance, item.DailyLeaveCount,
            item.HourlyLeaveMinutes, availableLeaveMinutes = Available(ledger, month),
            policy.MonthlyRegularMinutes, policy.OvertimeLimitMinutes,
            earnedOvertimeMinutes = days.Sum(x => x.EarnedOvertimeMinutes),
            creditedOvertimeMinutes = days.Sum(x => x.CreditedOvertimeMinutes)
        };
    }

    public async Task<List<Workday>> DaysAsync(int personId, DateTime from, DateTime to)
    {
        // Start at the month boundary even if the view begins mid-month: the caps
        // depend on already credited days. SQL only reads this employee's events.
        var start = MonthStart(from);
        var end = to.Date.AddDays(1);
        var punchEnd = end.AddDays(1);
        var person = await db.Personnel.AsNoTracking().Include(x => x.IdUserRuleNavigation).SingleAsync(x => x.Id == personId);
        var rule = person.IdUserRuleNavigation;
        var punches = await db.InOutTimes.AsNoTracking().Where(x => x.IdPersonnel == personId &&
            x.DateTime >= start && x.DateTime < punchEnd).OrderBy(x => x.DateTime).ThenBy(x => x.Id).ToListAsync();
        AttendanceTypeCalculator.Recalculate(punches, rule);
        var byDay = punches.ToLookup(x => AttendanceTypeCalculator.GetWorkDate(x.DateTime!.Value, rule));
        var requests = await db.WorkflowRequests.AsNoTracking().Where(x => x.Status == WorkflowRequestStatus.Approved &&
            x.PersonnelId == personId && x.WorkDate >= start && x.WorkDate < end && x.Kind != WorkflowRequestKind.ExtraLeave)
            .ToListAsync();
        var approved = requests.ToLookup(x => x.WorkDate);
        var holidays = (await db.Calendars.AsNoTracking().Where(x => x.IsHoliday == true && x.DateTime >= start &&
            x.DateTime < end).Select(x => x.DateTime!.Value.Date).ToListAsync()).ToHashSet();
        var policies = await db.LeavePolicies.AsNoTracking().Where(x => x.MonthStart >= start && x.MonthStart < end)
            .ToDictionaryAsync(x => x.MonthStart);
        var result = new List<Workday>();
        int regularRemaining = 0, overtimeRemaining = 0;
        var hired = (person.DateCreated ?? person.CreatedAt)?.Date;
        for (var day = start; day < end; day = day.AddDays(1))
        {
            var month = MonthStart(day);
            var policy = policies.GetValueOrDefault(month) ?? Defaults(month);
            if (day == month)
            {
                regularRemaining = policy.MonthlyRegularMinutes;
                overtimeRemaining = policy.OvertimeLimitMinutes;
            }
            var row = CalculateDay(day, rule, policy, byDay[day].ToList(), approved[day].ToList(),
                holidays.Contains(day) || day < hired, ref regularRemaining, ref overtimeRemaining);
            if (day >= from.Date) result.Add(row);
        }
        return result;
    }

    static Workday CalculateDay(DateTime day, UserRule? rule, LeavePolicy policy, List<InOutTime> punches,
        List<WorkflowRequest> approved, bool holiday, ref int regularRemaining, ref int overtimeRemaining)
    {
        var start = day + (rule?.TimeStart ?? TimeSpan.FromHours(8));
        var duration = policy.DailyWorkMinutes;
        if (rule?.TimeStart is TimeSpan shiftStart && rule.TimeEnd is TimeSpan shiftEnd && shiftEnd != shiftStart)
            duration = (int)((shiftEnd - shiftStart + TimeSpan.FromDays(1)).TotalMinutes % 1440);
        if (day.DayOfWeek == DayOfWeek.Wednesday) duration = Math.Min(duration, policy.WednesdayWorkMinutes);
        if (holiday || (day.DayOfWeek == DayOfWeek.Friday && rule?.AttendanceonFriday != true) ||
            (day.DayOfWeek == DayOfWeek.Thursday && rule?.AttendanceonThursday != true)) duration = 0;
        if (punches.FirstOrDefault() is { Type: false, DateTime: DateTime entry } && entry > start)
        {
            // An approved morning absence or mission can cover the original start.
            var firstCoverage = approved.Where(x => x.Kind is WorkflowRequestKind.HourlyLeave or WorkflowRequestKind.HourlyMission)
                .Select(x => x.StartAt!.Value).Append(entry).Min();
            var delay = Math.Clamp((int)(firstCoverage - start).TotalMinutes, 0, policy.FlexMinutes);
            start = start.AddMinutes(delay);
        }
        var end = start.AddMinutes(duration);
        var intervals = new List<TimeRange>();
        for (int i = 1; i < punches.Count; i++)
            if (punches[i - 1].Type == false && punches[i].Type == true)
                intervals.Add(new(punches[i - 1].DateTime!.Value, punches[i].DateTime!.Value));
        var worked = Minutes(intervals);
        foreach (var mission in approved.Where(x => x.Kind == WorkflowRequestKind.HourlyMission))
            intervals.Add(new(mission.StartAt!.Value, mission.EndAt!.Value));
        if (approved.Any(x => x.Kind == WorkflowRequestKind.DailyMission)) intervals.Add(new(start,end));
        var dutyRanges = Merge(intervals);
        var duty = Minutes(dutyRanges);
        if (approved.Any(x => x.Kind == WorkflowRequestKind.DailyLeave)) intervals.Add(new(start,end));
        foreach (var leave in approved.Where(x => x.Kind == WorkflowRequestKind.HourlyLeave))
            intervals.Add(new(leave.StartAt!.Value,leave.EndAt!.Value));
        var covered = Merge(intervals);
        var gaps = new List<TimeRange>();
        var cursor = start;
        foreach (var segment in covered.Where(x => x.End > start && x.Start < end))
        {
            if (segment.Start > cursor) gaps.Add(new(cursor,segment.Start));
            if (segment.End > cursor) cursor = segment.End;
        }
        if (cursor < end) gaps.Add(new(cursor,end));
        var missing = Minutes(gaps);
        var regular = Math.Min(duration - missing, regularRemaining);
        regularRemaining -= regular;
        var shiftDuty = dutyRanges.Sum(x => Math.Max(0,
            ((x.End < end ? x.End : end) - (x.Start > start ? x.Start : start)).TotalMinutes));
        var overtime = Math.Max(0, duty - Math.Min(regular, (int)shiftDuty));
        var eligible = day.DayOfWeek switch
        {
            DayOfWeek.Friday => rule?.FridayOverTime ?? rule?.OverTime,
            DayOfWeek.Thursday => rule?.ThursdayOverTime ?? rule?.OverTime,
            _ => rule?.OverTime
        };
        var creditedOt = eligible == false ? 0 : Math.Min(overtime, overtimeRemaining);
        overtimeRemaining -= creditedOt;
        var unpaired = punches.FirstOrDefault()?.Type == true || punches.LastOrDefault()?.Type == false;
        return new(day, duration, worked, regular + creditedOt, overtime, creditedOt, missing,
            !unpaired && missing == 0, gaps.FirstOrDefault()?.Start, gaps.FirstOrDefault()?.End,
            duration > 0 && punches.Count == 0 && approved.Count == 0, missing > 0,
            punches.Select(x => new DayPunch(x.Id,x.DateTime,x.Type,x.Source)).ToList(),
            approved.Select(x => x.Kind.ToString()).Distinct().ToArray(), gaps);
    }

    static int Minutes(IEnumerable<TimeRange> intervals) => (int)intervals.Sum(x => (x.End - x.Start).TotalMinutes);

    static List<TimeRange> Merge(List<TimeRange> intervals)
    {
        var result = new List<TimeRange>();
        foreach (var item in intervals.OrderBy(x => x.Start))
        {
            if (result.Count == 0 || result[^1].End < item.Start) result.Add(item);
            else if (item.End > result[^1].End) result[^1] = new(result[^1].Start,item.End);
        }
        return result;
    }

    public async Task<bool> CanRequestAsync(int personnelId, DateTime workDate, WorkflowRequestKind kind,
        DateTime? startAt, DateTime? endAt)
    {
        if (kind == WorkflowRequestKind.ExtraLeave) return true;
        var day = (await DaysAsync(personnelId, workDate, workDate)).Single();
        return kind switch
        {
            WorkflowRequestKind.AttendanceCorrection => !day.Complete && startAt <= DateTime.Now,
            WorkflowRequestKind.DailyLeave or WorkflowRequestKind.DailyMission => day.CanRequestDaily,
            WorkflowRequestKind.HourlyLeave or WorkflowRequestKind.HourlyMission =>
                day.Gaps.Any(x => startAt >= x.Start && endAt <= x.End && endAt > startAt),
            _ => false
        };
    }
}
