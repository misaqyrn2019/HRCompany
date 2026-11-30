using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.Group.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRCompany.Domain.Models;
using HRCompany.Application.DTOs.Group;
using HRCompany.Application.Exception;

namespace HRCompany.Application.Features.Group.Handlers.Commands
{
    public class CreateGroupCommandHandler : IRequestHandler<CreateGroupCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IGroupRepository _GroupRepository;
        public CreateGroupCommandHandler(IMapper mapper, IGroupRepository GroupRepository)
        {
            _mapper = mapper;
            _GroupRepository = GroupRepository;
        }

        public async Task<Unit> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.Group>(request.createGroupDto);
            query = await _GroupRepository.Add(query);
            return Unit.Value;
        }
    }
}
