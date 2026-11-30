using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.UserRule.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.UserRule.Handlers.Commands
{
    public class DeleteUserRuleCommandHandler : IRequestHandler<DeleteUserRuleCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IUserRuleRepository _userRuleRepository;
        public DeleteUserRuleCommandHandler(IMapper mapper, IUserRuleRepository userRuleRepository)
        {
            _mapper = mapper;
            _userRuleRepository = userRuleRepository;
        }
        public async Task<Unit> Handle(DeleteUserRuleCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.UserRule>(request.deleteUserRuleDto);
            await _userRuleRepository.Delete(request.deleteUserRuleDto.Id);

            return Unit.Value;
        }
    }
}
