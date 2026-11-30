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
    public class GetProvinceListRequestHandler :
        IRequestHandler<GetProvinceListRequest, List<ProvinceDto>>
    {
        public readonly IProvinceRepository _provinceRepository;
        private readonly IMapper _mapper;
        public GetProvinceListRequestHandler(IProvinceRepository ProvinceRepository, IMapper Mapper)
        {
            _provinceRepository = ProvinceRepository;
            _mapper = Mapper;
        }
        public async Task<List<ProvinceDto>> Handle(GetProvinceListRequest request, CancellationToken cancellationToken)
        {
            var query = await _provinceRepository.GetAll();

            return _mapper.Map<List<ProvinceDto>>(query);
        }
    }
}
