using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.UserRule;
using HRCompany.Application.Features.UserRule.Requests.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.UserRule.Handlers.Queries
{
    public class GetRuleByUserNameRequestHandler : IRequestHandler<GetRuleByUserNameRequest, UserRuleDto>
    {
        private readonly IMapper _mapper;
        private readonly IUserRuleRepository _userRuleRepository;
        public GetRuleByUserNameRequestHandler(IMapper mapper, IUserRuleRepository userRuleRepository)
        {
            _mapper = mapper;
            _userRuleRepository = userRuleRepository;
        }
        public async Task<UserRuleDto> Handle(GetRuleByUserNameRequest request, CancellationToken cancellationToken)
        {
            var query = await _userRuleRepository.GetRuleByUserName(request.UserName);
            return _mapper.Map<UserRuleDto>(query);
        }
    }
}
