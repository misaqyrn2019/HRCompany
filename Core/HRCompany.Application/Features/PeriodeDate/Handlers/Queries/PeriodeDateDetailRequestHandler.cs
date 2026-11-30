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
    public class PeriodeDateDetailRequestHandler : IRequestHandler<PeriodeDateDetailRequest, PeriodeDateDto>
    {
        private readonly IMapper _mapper;
        private readonly IPeriodeDateRepository _periodeDateRepository;
        public PeriodeDateDetailRequestHandler(IPeriodeDateRepository periodeDateRepository, IMapper mapper)
        {
            _mapper = mapper;
            _periodeDateRepository = periodeDateRepository;
        }
        public async Task<PeriodeDateDto> Handle(PeriodeDateDetailRequest request, CancellationToken cancellationToken)
        {
            var query = await _periodeDateRepository.GetDetail(request.Id);
            return _mapper.Map<PeriodeDateDto>(query);
        }
    }
}
