using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.UserRule;
using HRCompany.Application.Features.UserRule.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.UserRule.Handlers.Commands
{
    public class UpdateUserRuleCommandHandler : IRequestHandler<UpdateUserRuleCommand, UpdateUserRuleDto>
    {
        private readonly IMapper _mapper;
        private readonly IUserRuleRepository _userRuleRepository;
        public UpdateUserRuleCommandHandler(IMapper mapper, IUserRuleRepository userRuleRepository)
        {
            _mapper = mapper;
            _userRuleRepository = userRuleRepository;
        }

        public async Task<UpdateUserRuleDto> Handle(UpdateUserRuleCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.UserRule>(request.updateUserRuleDto);
            query = await _userRuleRepository.Update(query);

            return _mapper.Map<UpdateUserRuleDto>(query);
        }
    }
}
