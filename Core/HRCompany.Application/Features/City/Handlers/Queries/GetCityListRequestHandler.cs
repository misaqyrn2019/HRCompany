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
    public class GetCityListRequestHandler :
        IRequestHandler<GetCityListRequest, List<CityDto>>
    {
        public readonly ICityRepository _CityRepository;
        private readonly IMapper _mapper;
        public GetCityListRequestHandler(ICityRepository CityRepository, IMapper Mapper)
        {
            _CityRepository = CityRepository;
            _mapper = Mapper;
        }
        public async Task<List<CityDto>> Handle(GetCityListRequest request, CancellationToken cancellationToken)
        {
            var query = await _CityRepository.GetAll();

            return _mapper.Map<List<CityDto>>(query);
        }
    }
}
