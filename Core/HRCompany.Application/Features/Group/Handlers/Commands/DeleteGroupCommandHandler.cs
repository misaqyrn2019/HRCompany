using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.Group.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Group.Handlers.Commands
{
    public class DeleteGroupCommandHandler : IRequestHandler<DeleteGroupCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IGroupRepository _GroupRepository;
        public DeleteGroupCommandHandler(IMapper mapper, IGroupRepository GroupRepository)
        {
            _mapper = mapper;
            _GroupRepository = GroupRepository;
        }
        public async Task<Unit> Handle(DeleteGroupCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.Group>(request.deleteGroupDto);
            await _GroupRepository.Delete(query);

            return Unit.Value;
        }
    }
}
