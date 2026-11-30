using HRCompany.Application.DTOs.Calendar;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Calendar.Requests.Queries
{
    public class GetCalendarDetailRequest : IRequest<CalendarDto>
    {
        public GetCalendarDetailRequest(int Id)
        {
            this.Id = Id;
        }
        public int Id { get; set; }
    }
}
