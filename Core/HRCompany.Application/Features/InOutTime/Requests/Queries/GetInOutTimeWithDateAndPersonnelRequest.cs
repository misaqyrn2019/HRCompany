using HRCompany.Application.DTOs.InOutTime;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.InOutTime.Requests.Queries
{
    public class GetInOutTimeWithDateAndPersonnelRequest : IRequest<List<InOutTimeDto>>
    {
        public int? IdPersonnel { get; set; }
        public string? UserName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
