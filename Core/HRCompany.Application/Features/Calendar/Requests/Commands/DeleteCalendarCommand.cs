using HRCompany.Application.DTOs.Calendar;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Calendar.Requests.Commands
{
    public class DeleteCalendarCommand : IRequest<Unit>
    {
        public DeleteCalendarDto deleteCalendarDto { get; set; }
    }
}
