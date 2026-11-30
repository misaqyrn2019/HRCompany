using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.TypeLeaveRequest;
using HRCompany.Application.Features.TypeLeaveRequest.Requests.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.TypeLeaveRequest.Handlers.Queries
{
    public class GetTypeLeaveRequestDetailRequestHandler :
        IRequestHandler<GetTypeLeaveRequestDetailRequest, TypeLeaveRequestDto>
    {
        private readonly IMapper _mapper;
        private readonly ITypeLeaveRequestRepository _TypeLeaveRequestRepository;
        public GetTypeLeaveRequestDetailRequestHandler(IMapper mapper, ITypeLeaveRequestRepository TypeLeaveRequestRepository)
        {
            _mapper = mapper;
            _TypeLeaveRequestRepository = TypeLeaveRequestRepository;
        }

        public async Task<TypeLeaveRequestDto> Handle(GetTypeLeaveRequestDetailRequest request, CancellationToken cancellationToken)
        {
            var query = await _TypeLeaveRequestRepository.GetDetail(request.Id);

            return _mapper.Map<TypeLeaveRequestDto>(query);
        }
    }
}
