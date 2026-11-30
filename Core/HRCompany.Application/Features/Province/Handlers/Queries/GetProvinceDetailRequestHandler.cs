using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.Province;
using HRCompany.Application.Features.Province.Requests.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Province.Handlers.Queries
{
    public class GetProvinceDetailRequestHandler :
        IRequestHandler<GetProvinceDetailRequest, ProvinceDto>
    {
        private readonly IMapper _mapper;
        private readonly IProvinceRepository _ProvinceRepository;
        public GetProvinceDetailRequestHandler(IMapper mapper, IProvinceRepository provinceRepository)
        {
            _mapper = mapper;
            _ProvinceRepository = provinceRepository;
        }

        public async Task<ProvinceDto> Handle(GetProvinceDetailRequest request, CancellationToken cancellationToken)
        {
            var query = await _ProvinceRepository.GetDetail(request.Id);

            return _mapper.Map<ProvinceDto>(query);
        }
    }
}
