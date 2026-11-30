using HRCompany.Domain.Models;

namespace HRCompany.Domain.Services
{
    public static class AttendanceTypeCalculator
    {
        public static void Recalculate(IEnumerable<InOutTime> records, UserRule? rule)
        {
            var workdays = records.Where(x => x.DateTime.HasValue)
                .GroupBy(x => GetWorkDate(x.DateTime!.Value, rule))
                .OrderBy(x => x.Key);

            foreach (var workday in workdays)
            {
                var ordered = workday.OrderBy(x => x.DateTime).ThenBy(x => x.Id).ToList();
                var firstIsExit = IsCloserToShiftEnd(ordered[0].DateTime!.Value, workday.Key, rule);

                for (var index = 0; index < ordered.Count; index++)
                    ordered[index].Type = (index % 2 == 0) == firstIsExit;
            }
        }

        public static DateTime GetWorkDate(DateTime value, UserRule? rule)
        {
            // During the off-shift interval, attribute a late exit or early arrival
            // to the closer shift. This keeps a flexible overnight exit with its entry.
            return IsNightShift(rule) && value.TimeOfDay <=
                rule!.TimeEnd!.Value + (rule.TimeStart!.Value - rule.TimeEnd.Value) / 2
                ? value.Date.AddDays(-1)
                : value.Date;
        }

        private static bool IsNightShift(UserRule? rule) =>
            rule?.TimeStart is TimeSpan start && rule.TimeEnd is TimeSpan end && end < start;

        private static bool IsCloserToShiftEnd(DateTime punch, DateTime day, UserRule? rule)
        {
            var start = rule?.TimeStart ?? TimeSpan.FromHours(8);
            var end = rule?.TimeEnd ?? start.Add(TimeSpan.FromHours(day.DayOfWeek == DayOfWeek.Wednesday ? 8 : 9));

            var elapsed = punch - day;
            if (IsNightShift(rule))
                end += TimeSpan.FromDays(1);

            return (elapsed - end).Duration() < (elapsed - start).Duration();
        }
    }
}
