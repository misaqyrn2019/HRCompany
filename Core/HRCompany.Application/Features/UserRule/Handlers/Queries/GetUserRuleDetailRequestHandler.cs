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
    public class GetUserRuleDetailRequestHandler :
        IRequestHandler<GetUserRuleDetailRequest, UserRuleDto>
    {
        private readonly IMapper _mapper;
        private readonly IUserRuleRepository _UserRuleRepository;
        public GetUserRuleDetailRequestHandler(IMapper mapper, IUserRuleRepository userRuleRepository)
        {
            _mapper = mapper;
            _UserRuleRepository = userRuleRepository;
        }

        public async Task<UserRuleDto> Handle(GetUserRuleDetailRequest request, CancellationToken cancellationToken)
        {
            var query = await _UserRuleRepository.GetDetail(request.Id);

            return _mapper.Map<UserRuleDto>(query);
        }
    }
}
