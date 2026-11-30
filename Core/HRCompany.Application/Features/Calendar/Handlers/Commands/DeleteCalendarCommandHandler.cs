using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.Calendar.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Calendar.Handlers.Commands
{
    public class DeleteCalendarCommandHandler : IRequestHandler<DeleteCalendarCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly ICalendarRepository _CalendarRepository;
        public DeleteCalendarCommandHandler(IMapper mapper, ICalendarRepository CalendarRepository)
        {
            _mapper = mapper;
            _CalendarRepository = CalendarRepository;
        }
        public async Task<Unit> Handle(DeleteCalendarCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.Calendar>(request.deleteCalendarDto);
            await _CalendarRepository.Delete(query);

            return Unit.Value;
        }
    }
}
