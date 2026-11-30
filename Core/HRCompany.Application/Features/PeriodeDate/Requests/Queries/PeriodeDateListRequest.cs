using HRCompany.Application.DTOs.PeriodeDate;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.PeriodeDate.Requests.Queries
{
    public class PeriodeDateListRequest : IRequest<List<PeriodeDateDto>>
    {
    }
}
