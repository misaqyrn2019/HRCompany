using HRCompany.Application.DTOs.PeriodeDate;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.PeriodeDate.Requests.Queries
{
    public class PeriodeDateDetailRequest : IRequest<PeriodeDateDto>
    {
        public int Id { get; set; }
    }
}
