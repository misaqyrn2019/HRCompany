using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.Calendar;
using HRCompany.Application.Features.Calendar.Requests.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Calendar.Handlers.Queries
{
    public class GetCalendarDetailRequestHandler :
        IRequestHandler<GetCalendarDetailRequest, CalendarDto>
    {
        private readonly IMapper _mapper;
        private readonly ICalendarRepository _CalendarRepository;
        public GetCalendarDetailRequestHandler(IMapper mapper, ICalendarRepository CalendarRepository)
        {
            _mapper = mapper;
            _CalendarRepository = CalendarRepository;
        }

        public async Task<CalendarDto> Handle(GetCalendarDetailRequest request, CancellationToken cancellationToken)
        {
            var query = await _CalendarRepository.GetDetail(request.Id);

            return _mapper.Map<CalendarDto>(query);
        }
    }
}
