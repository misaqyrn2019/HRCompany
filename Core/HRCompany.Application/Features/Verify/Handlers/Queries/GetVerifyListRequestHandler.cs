using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.Verify;
using HRCompany.Application.Features.Verify.Requests.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Verify.Handlers.Queries
{
    public class GetVerifyListRequestHandler :
        IRequestHandler<GetVerifyListRequest, List<VerifyDto>>
    {
        public readonly IVerifyRepository _VerifyRepository;
        private readonly IMapper _mapper;
        public GetVerifyListRequestHandler(IVerifyRepository VerifyRepository, IMapper Mapper)
        {
            _VerifyRepository = VerifyRepository;
            _mapper = Mapper;
        }
        public async Task<List<VerifyDto>> Handle(GetVerifyListRequest request, CancellationToken cancellationToken)
        {
            var query = await _VerifyRepository.GetAll();

            return _mapper.Map<List<VerifyDto>>(query);
        }
    }
}
