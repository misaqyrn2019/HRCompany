using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.PeriodeDate;
using HRCompany.Application.Features.PeriodeDate.Requests.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.PeriodeDate.Handlers.Queries
{
    public class PeriodeDateGetLastRequestHandler : IRequestHandler<PeriodeDateGetLastRequest, PeriodeDateDto>
    {
        private readonly IMapper _mapper;
        private readonly IPeriodeDateRepository _periodeDateRepository;
        public PeriodeDateGetLastRequestHandler(IMapper mapper, IPeriodeDateRepository periodeDateRepository)
        {
            _mapper = mapper;
            _periodeDateRepository = periodeDateRepository;
        }
        public async Task<PeriodeDateDto> Handle(PeriodeDateGetLastRequest request, CancellationToken cancellationToken)
        {
            var query = await _periodeDateRepository.GetLastPeriodeDate();
            return _mapper.Map<PeriodeDateDto>(query);
        }
    }
}
