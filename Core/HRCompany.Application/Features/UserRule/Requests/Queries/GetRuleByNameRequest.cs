using HRCompany.Application.DTOs.UserRule;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.UserRule.Requests.Queries
{
    public class GetRuleByNameRequest : IRequest<UserRuleDto>
    {
        public string Name { get; set; }
        public GetRuleByNameRequest(string _name)
        {
            Name = _name;
        }
    }
}
