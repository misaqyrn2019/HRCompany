using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.City;
using HRCompany.Application.Features.City.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.City.Handlers.Commands
{
    public class UpdateCityCommandHandler : IRequestHandler<UpdateCityCommand, UpdateCityDto>
    {
        private readonly IMapper _mapper;
        private readonly ICityRepository _CityRepository;
        public UpdateCityCommandHandler(IMapper mapper,ICityRepository CityRepository)
        {
            _mapper = mapper;
            _CityRepository = CityRepository;
        }

        public async Task<UpdateCityDto> Handle(UpdateCityCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.City>(request.updateCityDto);
            query = await _CityRepository.Update(query);

            return _mapper.Map<UpdateCityDto>(query);
        }
    }
}
