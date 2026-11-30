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
    public class PeriodeDateListRequestHandler : IRequestHandler<PeriodeDateListRequest, List<PeriodeDateDto>>
    {
        private readonly IMapper _mapper;
        private readonly IPeriodeDateRepository _periodeDateRepository;
        public PeriodeDateListRequestHandler(IMapper mapper, IPeriodeDateRepository periodeDateRepository)
        {
            _mapper = mapper;
            _periodeDateRepository = periodeDateRepository;
        }
        public async Task<List<PeriodeDateDto>> Handle(PeriodeDateListRequest request, CancellationToken cancellationToken)
        {
            var query = await _periodeDateRepository.GetAll();
            return _mapper.Map<List<PeriodeDateDto>>(query);
        }
    }
}
