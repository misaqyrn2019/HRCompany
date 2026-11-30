using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.UserRule
{
    public class UpdateUserRuleDto : UserRuleDto
    {
        public int Id { get; set; }
        public string? RuleName { get; set; }
        public TimeSpan? TimeStart { get; set; }
        public TimeSpan? TimeEnd { get; set; }
        public TimeSpan? HourDifferently { get; set; }
        public TimeSpan? MinutesDifferently { get; set; }
        public TimeSpan? MinutesLeave { get; set; }
        public bool OverTime { get; set; }
        public bool ThursdayOverTime { get; set; }
        public bool FridayOverTime { get; set; }
        public bool AttendanceonThursday { get; set; }
        public bool AttendanceonFriday { get; set; }
        public bool? IsHolidayIfMission { get; set; }
        public TimeSpan? Time { get; set; }
        public DateTime? IsHolidayIfMissionFromDate { get; set; }
        public DateTime? IsHolidayIfMissionToDate { get; set; }
        public bool? IsTransportaion { get; set; }
        public DateTime? IsTransportaionFromDate { get; set; }
        public DateTime? IsTransportationToDate { get; set; }
    }
    public class UpdateUserRuleDto2
    {
        public int Id { get; set; }
        public string? RuleName { get; set; }
        public DateTime? TimeStart { get; set; }
        public DateTime? TimeEnd { get; set; }
        public DateTime? HourDifferently { get; set; }
        public DateTime? MinutesDifferently { get; set; }
        public DateTime? MinutesLeave { get; set; }
        public bool OverTime { get; set; }
        public bool ThursdayOverTime { get; set; }
        public bool FridayOverTime { get; set; }
        public bool AttendanceonThursday { get; set; }
        public bool AttendanceonFriday { get; set; }
        public bool? IsHolidayIfMission { get; set; }
        public DateTime? Time { get; set; }
        public DateTime? IsHolidayIfMissionFromDate { get; set; }
        public DateTime? IsHolidayIfMissionToDate { get; set; }
        public bool? IsTransportaion { get; set; }
        public DateTime? IsTransportaionFromDate { get; set; }
        public DateTime? IsTransportationToDate { get; set; }
    }
}
