using HRCompany.Application.DTOs.Personnel;
using HRCompany.Application.DTOs.TypeLeaveRequest;
using HRCompany.Application.DTOs.Verify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.LeaveRequest
{
    public class LeaveRequestDto
    {
        public long Id { get; set; }
        public int? IdPersonnel { get; set; }
        public int? IdType { get; set; }
        public DateTime? DateStart { get; set; }
        public TimeSpan? TimeStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public TimeSpan? TimeEnd { get; set; }
        public int? IdVerify { get; set; }

        public virtual PersonnelDto? IdPersonnelNavigation { get; set; }
        public virtual TypeLeaveRequestDto? IdTypeNavigation { get; set; }
        public virtual VerifyDto? IdVerifyNavigation { get; set; }
    }
}
