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
    public class GetTypeLeaveRequestListRequestHandler :
        IRequestHandler<GetTypeLeaveRequestListRequest, List<TypeLeaveRequestDto>>
    {
        public readonly ITypeLeaveRequestRepository _TypeLeaveRequestRepository;
        private readonly IMapper _mapper;
        public GetTypeLeaveRequestListRequestHandler(ITypeLeaveRequestRepository TypeLeaveRequestRepository, IMapper Mapper)
        {
            _TypeLeaveRequestRepository = TypeLeaveRequestRepository;
            _mapper = Mapper;
        }
        public async Task<List<TypeLeaveRequestDto>> Handle(GetTypeLeaveRequestListRequest request, CancellationToken cancellationToken)
        {
            var query = await _TypeLeaveRequestRepository.GetAll();

            return _mapper.Map<List<TypeLeaveRequestDto>>(query);
        }
    }
}
