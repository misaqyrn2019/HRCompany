using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.Group;
using HRCompany.Application.Features.Group.Requests.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Group.Handlers.Queries
{
    public class GetGroupDetailRequestHandler :
        IRequestHandler<GetGroupDetailRequest, GroupDto>
    {
        private readonly IMapper _mapper;
        private readonly IGroupRepository _GroupRepository;
        public GetGroupDetailRequestHandler(IMapper mapper, IGroupRepository GroupRepository)
        {
            _mapper = mapper;
            _GroupRepository = GroupRepository;
        }

        public async Task<GroupDto> Handle(GetGroupDetailRequest request, CancellationToken cancellationToken)
        {
            var query = await _GroupRepository.GetDetail(request.Id);

            return _mapper.Map<GroupDto>(query);
        }
    }
}
