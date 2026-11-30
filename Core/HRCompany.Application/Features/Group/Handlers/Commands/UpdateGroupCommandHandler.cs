using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.Group;
using HRCompany.Application.Features.Group.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Group.Handlers.Commands
{
    public class UpdateGroupCommandHandler : IRequestHandler<UpdateGroupCommand, UpdateGroupDto>
    {
        private readonly IMapper _mapper;
        private readonly IGroupRepository _GroupRepository;
        public UpdateGroupCommandHandler(IMapper mapper,IGroupRepository GroupRepository)
        {
            _mapper = mapper;
            _GroupRepository = GroupRepository;
        }

        public async Task<UpdateGroupDto> Handle(UpdateGroupCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.Group>(request.updateGroupDto);
            query = await _GroupRepository.Update(query);

            return _mapper.Map<UpdateGroupDto>(query);
        }
    }
}
