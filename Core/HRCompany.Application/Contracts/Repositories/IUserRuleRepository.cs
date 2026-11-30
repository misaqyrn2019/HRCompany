using HRCompany.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface IUserRuleRepository : IGenericRepository<UserRule>
    {
        public new Task<List<UserRule>> GetAll();
        public Task<UserRule> GetRuleByUserName(string UserName);
        public Task<UserRule> GetRuleByRuleName(string RuleName);
        public new Task<UserRule> Add(UserRule UserRule);
        public new Task<UserRule> Update(UserRule UserRule);
        public Task Delete(int Id);
    }
}
