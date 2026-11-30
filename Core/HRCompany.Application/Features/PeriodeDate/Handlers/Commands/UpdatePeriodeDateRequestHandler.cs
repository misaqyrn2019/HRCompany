using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.PeriodeDate;
using HRCompany.Application.Features.PeriodeDate.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.PeriodeDate.Handlers.Commands
{
    public class UpdatePeriodeDateRequestHandler : IRequestHandler<UpdatePeriodeDateRequest, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IPeriodeDateRepository _periodeDateRepository;
        public UpdatePeriodeDateRequestHandler(IMapper mapper, IPeriodeDateRepository periodeDateRepository)
        {
            _mapper = mapper;
            _periodeDateRepository = periodeDateRepository;
        }
        public async Task<Unit> Handle(UpdatePeriodeDateRequest request, CancellationToken cancellationToken)
        {
            await _periodeDateRepository.Update(_mapper.Map<Domain.Models.PeriodeDate>(request.updatePeriodeDto));
            return Unit.Value;
        }
    }
}
