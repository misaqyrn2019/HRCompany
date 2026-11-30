using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    [Table("UserRule")]
    public partial class UserRule
    {
        public UserRule()
        {
            Personnel = new HashSet<Personnel>();
        }

        [Key]
        public int Id { get; set; }
        [StringLength(50)]
        public string? RuleName { get; set; }
        public TimeSpan? TimeStart { get; set; }
        public TimeSpan? TimeEnd { get; set; }
        public TimeSpan? HourDifferently { get; set; }
        public TimeSpan? MinutesDifferently { get; set; }
        public TimeSpan? MinutesLeave { get; set; }
        public bool? OverTime { get; set; }
        public bool? ThursdayOverTime { get; set; }
        public bool? FridayOverTime { get; set; }
        public bool? AttendanceonThursday { get; set; }
        public bool? AttendanceonFriday { get; set; }
        public bool? IsHolidayIfMission { get; set; }
        public TimeSpan? Time { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? IsHolidayIfMissionFromDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? IsHolidayIfMissionToDate { get; set; }
        public bool? IsTransportaion { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? IsTransportaionFromDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? IsTransportationToDate { get; set; }

        [InverseProperty("IdUserRuleNavigation")]
        public virtual ICollection<Personnel> Personnel { get; set; }
    }
}
