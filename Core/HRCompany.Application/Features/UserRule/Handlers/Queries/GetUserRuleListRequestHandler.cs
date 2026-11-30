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
    public class GetUserRuleListRequestHandler :
        IRequestHandler<GetUserRuleListRequest, List<UserRuleDto>>
    {
        public readonly IUserRuleRepository _userRuleRepository;
        private readonly IMapper _mapper;
        public GetUserRuleListRequestHandler(IUserRuleRepository UserRuleRepository, IMapper Mapper)
        {
            _userRuleRepository = UserRuleRepository;
            _mapper = Mapper;
        }
        public async Task<List<UserRuleDto>> Handle(GetUserRuleListRequest request, CancellationToken cancellationToken)
        {
            var query = await _userRuleRepository.GetAll();

            return _mapper.Map<List<UserRuleDto>>(query);
        }
    }
}
