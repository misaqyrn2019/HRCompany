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
    public class GetCalendarListRequestHandler :
        IRequestHandler<GetCalendarListRequest, List<CalendarDto>>
    {
        public readonly ICalendarRepository _CalendarRepository;
        private readonly IMapper _mapper;
        public GetCalendarListRequestHandler(ICalendarRepository CalendarRepository, IMapper Mapper)
        {
            _CalendarRepository = CalendarRepository;
            _mapper = Mapper;
        }
        public async Task<List<CalendarDto>> Handle(GetCalendarListRequest request, CancellationToken cancellationToken)
        {
            var query = await _CalendarRepository.GetAll();

            return _mapper.Map<List<CalendarDto>>(query);
        }
    }
}
