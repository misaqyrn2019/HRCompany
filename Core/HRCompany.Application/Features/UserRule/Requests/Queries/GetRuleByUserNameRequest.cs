using HRCompany.Application.DTOs.UserRule;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.UserRule.Requests.Queries
{
    public class GetRuleByUserNameRequest : IRequest<UserRuleDto>
    {
        public string UserName { get; set; }
        public GetRuleByUserNameRequest(string UserName)
        {
            this.UserName = UserName;
        }
    }
}
