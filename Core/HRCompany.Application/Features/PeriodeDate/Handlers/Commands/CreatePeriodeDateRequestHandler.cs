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
    public class CreatePeriodeDateRequestHandler : IRequestHandler<CreatePeriodeDateRequest, CreatePeriodeDateDto>
    {
        private readonly IMapper _mapper;
        private readonly IPeriodeDateRepository _periodeDateRepository;
        public CreatePeriodeDateRequestHandler(IMapper mapper, IPeriodeDateRepository periodeDateRepository)
        {
            _mapper = mapper;
            _periodeDateRepository = periodeDateRepository;
        }
        public async Task<CreatePeriodeDateDto> Handle(CreatePeriodeDateRequest request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.PeriodeDate>(request.periodeDate);
            await _periodeDateRepository.Add(query);
            return request.periodeDate;
        }
    }
}
