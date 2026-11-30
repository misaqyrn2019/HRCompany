using HRCompany.Application.DTOs.PeriodeDate;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.PeriodeDate.Requests.Commands
{
    public class UpdatePeriodeDateRequest : IRequest<Unit>
    {
        public UpdatePeriodeDateDto updatePeriodeDto { get; set; }
    }
}
