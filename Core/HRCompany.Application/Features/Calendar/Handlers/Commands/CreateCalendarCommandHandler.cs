using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.Calendar.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRCompany.Domain.Models;
using HRCompany.Application.DTOs.Calendar;
using HRCompany.Application.Exception;

namespace HRCompany.Application.Features.Calendar.Handlers.Commands
{
    public class CreateCalendarCommandHandler : IRequestHandler<CreateCalendarCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly ICalendarRepository _CalendarRepository;
        public CreateCalendarCommandHandler(IMapper mapper, ICalendarRepository CalendarRepository)
        {
            _mapper = mapper;
            _CalendarRepository = CalendarRepository;
        }

        public async Task<Unit> Handle(CreateCalendarCommand request, CancellationToken cancellationToken)
        {
                var query = _mapper.Map<Domain.Models.Calendar>(request.createCalendarDto);
                query = await _CalendarRepository.Add(query);

                return Unit.Value;
        }
    }
}
