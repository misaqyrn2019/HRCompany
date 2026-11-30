using HRCompany.Application.DTOs.City;
using HRCompany.Application.DTOs.Group;
using HRCompany.Application.DTOs.InOutTime;
using HRCompany.Application.DTOs.LeaveRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.Personnel
{
    public class PersonnelDto
    {
        public PersonnelDto()
        {
            InOutTimes = new HashSet<InOutTimeDto>();
            LeaveRequests = new HashSet<LeaveRequestDto>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Family { get; set; }
        public DateTime? Bithday { get; set; }
        public string? FatherName { get; set; }
        public int? IdCity { get; set; }
        public string? Address { get; set; }
        public string? Password { get; set; }
        public long? CodePersonnel { get; set; }
        public string? UserName { get; set; }
        public string? Description { get; set; }
        public DateTime? DateCreated { get; set; }
        public int? IdGroup { get; set; }
        public bool? Enable { get; set; }

        public virtual CityDto? IdCityNavigation { get; set; }
        public virtual GroupDto? IdGroupNavigation { get; set; }
        public virtual ICollection<InOutTimeDto> InOutTimes { get; set; }
        public virtual ICollection<LeaveRequestDto> LeaveRequests { get; set; }
    }
}
