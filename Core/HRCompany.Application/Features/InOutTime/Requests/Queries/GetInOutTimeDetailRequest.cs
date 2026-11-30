using HRCompany.Application.DTOs.InOutTime;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.InOutTime.Requests.Queries
{
    public class GetInOutTimeDetailRequest : IRequest<InOutTimeDto>
    {
        public long Id { get; set; }
    }
}
