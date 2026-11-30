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
    public class GetGroupListRequestHandler :
        IRequestHandler<GetGroupListRequest, List<GroupDto>>
    {
        public readonly IGroupRepository _GroupRepository;
        private readonly IMapper _mapper;
        public GetGroupListRequestHandler(IGroupRepository GroupRepository, IMapper Mapper)
        {
            _GroupRepository = GroupRepository;
            _mapper = Mapper;
        }
        public async Task<List<GroupDto>> Handle(GetGroupListRequest request, CancellationToken cancellationToken)
        {
            var query = await _GroupRepository.GetAll();

            return _mapper.Map<List<GroupDto>>(query);
        }
    }
}
