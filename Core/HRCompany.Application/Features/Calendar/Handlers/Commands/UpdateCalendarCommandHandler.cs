using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.Calendar;
using HRCompany.Application.Features.Calendar.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Calendar.Handlers.Commands
{
    public class UpdateCalendarCommandHandler : IRequestHandler<UpdateCalendarCommand, UpdateCalendarDto>
    {
        private readonly IMapper _mapper;
        private readonly ICalendarRepository _CalendarRepository;
        public UpdateCalendarCommandHandler(IMapper mapper,ICalendarRepository CalendarRepository)
        {
            _mapper = mapper;
            _CalendarRepository = CalendarRepository;
        }

        public async Task<UpdateCalendarDto> Handle(UpdateCalendarCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.Calendar>(request.updateCalendarDto);
            query = await _CalendarRepository.Update(query);

            return _mapper.Map<UpdateCalendarDto>(query);
        }
    }
}
