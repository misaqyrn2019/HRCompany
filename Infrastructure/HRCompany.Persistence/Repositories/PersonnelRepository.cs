using HRCompany.Application.Contracts.Repositories;
using HRCompany.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Persistence.Repositories
{
    public class PersonnelRepository :
        GenericRepository<Personnel>, IPersonnelRepository
    {
        private readonly HRCompanyDbContext _context;

        public PersonnelRepository(HRCompanyDbContext context) :
            base(context)
        {
            _context = context;
        }
        public Task<Personnel> Add(Personnel entity)
        {
            throw new NotImplementedException();
        }

        public Task Delete(Personnel entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Exist(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Personnel>> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<Personnel> GetDetail(string UserName)
        {
            return await _context.Personnel
                .Include(x => x.IdUserRuleNavigation)
                .Where(x => x.UserName == UserName)
                .SingleOrDefaultAsync();
        }

        public async Task<Personnel> GetDetail(int Id) =>
            await _context.Personnel.Include(x => x.IdUserRuleNavigation)
                .SingleOrDefaultAsync(x => x.Id == Id);

        public Task<List<PersonnelOption>> GetOptions() =>
            _context.Personnel.AsNoTracking().OrderBy(x => x.Family).ThenBy(x => x.Name).ThenBy(x => x.Id)
                .Select(x => new PersonnelOption(x.Id, (x.Name ?? "") + " " + (x.Family ?? ""), x.UserName, x.Enable == true))
                .ToListAsync();

        public Task<Personnel> Update(Personnel entity)
        {
            throw new NotImplementedException();
        }
    }
}
