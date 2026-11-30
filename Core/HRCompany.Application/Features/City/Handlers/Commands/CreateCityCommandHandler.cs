using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.City.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRCompany.Domain.Models;
using HRCompany.Application.DTOs.City;
using HRCompany.Application.Exception;

namespace HRCompany.Application.Features.City.Handlers.Commands
{
    public class CreateCityCommandHandler : IRequestHandler<CreateCityCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly ICityRepository _CityRepository;
        public CreateCityCommandHandler(IMapper mapper, ICityRepository CityRepository)
        {
            _mapper = mapper;
            _CityRepository = CityRepository;
        }

        public async Task<Unit> Handle(CreateCityCommand request, CancellationToken cancellationToken)
        {
                var query = _mapper.Map<Domain.Models.City>(request.createCityDto);
                query = await _CityRepository.Add(query);

                return Unit.Value;
        }
    }
}
