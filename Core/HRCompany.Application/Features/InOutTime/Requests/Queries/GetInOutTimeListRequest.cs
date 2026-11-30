using HRCompany.Application.DTOs.InOutTime;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.InOutTime.Requests.Queries
{
    public class GetInOutTimeListRequest : IRequest<List<InOutTimeDto>>
    {
        public DateTime? FromWorkDate { get; init; }
        public DateTime? ToWorkDate { get; init; }
        public int? PersonnelId { get; init; }
    }
}
