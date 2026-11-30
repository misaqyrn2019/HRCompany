using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.Province;
using HRCompany.Application.Features.Province.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Province.Handlers.Commands
{
    public class UpdateProvinceCommandHandler : IRequestHandler<UpdateProvinceCommand, UpdateProvinceDto>
    {
        private readonly IMapper _mapper;
        private readonly IProvinceRepository _provinceRepository;
        public UpdateProvinceCommandHandler(IMapper mapper,IProvinceRepository provinceRepository)
        {
            _mapper = mapper;
            _provinceRepository = provinceRepository;
        }

        public async Task<UpdateProvinceDto> Handle(UpdateProvinceCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.Province>(request.updateprovinceDto);
            query = await _provinceRepository.Update(query);

            return _mapper.Map<UpdateProvinceDto>(query);
        }
    }
}
