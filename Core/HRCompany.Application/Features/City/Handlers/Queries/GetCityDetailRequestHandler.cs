using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.City;
using HRCompany.Application.Features.City.Requests.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.City.Handlers.Queries
{
    public class GetCityDetailRequestHandler :
        IRequestHandler<GetCityDetailRequest, CityDto>
    {
        private readonly IMapper _mapper;
        private readonly ICityRepository _CityRepository;
        public GetCityDetailRequestHandler(IMapper mapper, ICityRepository CityRepository)
        {
            _mapper = mapper;
            _CityRepository = CityRepository;
        }

        public async Task<CityDto> Handle(GetCityDetailRequest request, CancellationToken cancellationToken)
        {
            var query = await _CityRepository.GetDetail(request.Id);

            return _mapper.Map<CityDto>(query);
        }
    }
}
