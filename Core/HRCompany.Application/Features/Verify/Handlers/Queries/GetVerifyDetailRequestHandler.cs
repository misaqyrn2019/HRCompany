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
    public class GetVerifyDetailRequestHandler :
        IRequestHandler<GetVerifyDetailRequest, VerifyDto>
    {
        private readonly IMapper _mapper;
        private readonly IVerifyRepository _VerifyRepository;
        public GetVerifyDetailRequestHandler(IMapper mapper, IVerifyRepository VerifyRepository)
        {
            _mapper = mapper;
            _VerifyRepository = VerifyRepository;
        }

        public async Task<VerifyDto> Handle(GetVerifyDetailRequest request, CancellationToken cancellationToken)
        {
            var query = await _VerifyRepository.GetDetail(request.Id);

            return _mapper.Map<VerifyDto>(query);
        }
    }
}
