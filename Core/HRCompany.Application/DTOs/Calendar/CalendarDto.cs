using HRCompany.Application.DTOs.Personnel;
using HRCompany.Application.DTOs.Province;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.Calendar
{
    public class CalendarDto : ICalendarDto
    {
        public int Id { get; set; }
        public DateTime? DateTime { get; set; }
        public bool? IsHoliday { get; set; }
        public bool? IsOvertime { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
    }
}
