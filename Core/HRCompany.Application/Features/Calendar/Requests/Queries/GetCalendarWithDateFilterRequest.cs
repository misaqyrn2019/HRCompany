using HRCompany.Application.DTOs.Calendar;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Calendar.Requests.Queries
{
    public class GetCalendarWithDateFilterRequest : IRequest<List<CalendarDto>>
    {
        public GetCalendarWithDateFilterRequest(DateTime _FromDate,DateTime _ToDate)
        {
            this.FromDate = _FromDate;
            this.ToDate = _ToDate;
        }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
