using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.UserRule;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Persistence.Repositories
{
    public class UserRuleRepository : GenericRepository<Domain.Models.UserRule>, IUserRuleRepository
    {
        private HRCompanyDbContext _dbContext;
        public UserRuleRepository(HRCompanyDbContext dbContext): base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Domain.Models.UserRule> Add(Domain.Models.UserRule UserRule)
        {
            EnsureEditableRule(UserRule.RuleName);
            _dbContext.Entry(UserRule).State = EntityState.Added;
            await _dbContext.SaveChangesAsync();
            return UserRule;
        }

        public async Task Delete(int Id)
        {
            await Delete(new Domain.Models.UserRule { Id = Id });
        }

        public async Task Delete(Domain.Models.UserRule UserRule)
        {
            var rule = await FindRule(UserRule.Id);
            EnsureEditableRule(rule.RuleName);
            if (await _dbContext.Personnel.AnyAsync(x => x.IdUserRule == rule.Id))
                throw new InvalidOperationException("این قانون به پرسنل اختصاص داده شده و قابل حذف نیست.");
            _dbContext.UserRules.Remove(rule);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Domain.Models.UserRule> GetRuleByRuleName(string RuleName) =>
            await _dbContext.UserRules.Where(x => x.RuleName == RuleName).FirstOrDefaultAsync();

        public async Task<Domain.Models.UserRule> GetRuleByUserName(string UserName)
        {
            return await _dbContext.Personnel.Where(x => x.UserName == UserName)
                .Select(x => x.IdUserRuleNavigation).FirstOrDefaultAsync();
        }

        public async Task<Domain.Models.UserRule> Update(Domain.Models.UserRule userRule)
        {
            var query = await FindRule(userRule.Id);
            EnsureEditableRule(query.RuleName);
            EnsureEditableRule(userRule.RuleName);
            _dbContext.Entry(query).CurrentValues.SetValues(userRule);
            await _dbContext.SaveChangesAsync();
            return query;
        }

        async Task<List<Domain.Models.UserRule>> IUserRuleRepository.GetAll() =>
            await _dbContext.UserRules.ToListAsync();

        private async Task<Domain.Models.UserRule> FindRule(int id) =>
            await _dbContext.UserRules.FindAsync(id) ?? throw new KeyNotFoundException("قانون شیفت پیدا نشد.");

        private static void EnsureEditableRule(string? name)
        {
            if (string.Equals(name?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("قانون سیستمی Admin قابل تغییر نیست.");
        }
    }
}
