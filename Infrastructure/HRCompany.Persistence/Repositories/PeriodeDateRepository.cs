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
    public class PeriodeDateRepository : GenericRepository<PeriodeDate>, IPeriodeDateRepository
    {
        private readonly HRCompanyDbContext _dbcontext;
        public PeriodeDateRepository(HRCompanyDbContext dbcontext)
            : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<PeriodeDate> Add(PeriodeDate periodeDate)
        {
            _dbcontext.Entry(periodeDate).State = EntityState.Added;
            await _dbcontext.SaveChangesAsync();
            return periodeDate;
        }
        public async Task Delete(int Id)
        {
            var query = await _dbcontext.PeriodeDates.FindAsync(Id);
            _dbcontext.Entry(query).State = EntityState.Deleted;
            await _dbcontext.SaveChangesAsync();
        }
        public async Task<bool> Exist(int Id)
        {
            var query = await _dbcontext.PeriodeDates.FindAsync(Id);
            return query == null ? false : true;
        }
        public async Task<List<PeriodeDate>> GetAll() =>
            await _dbcontext.PeriodeDates
            .OrderBy(x => x.DateStart)
            .ThenBy(x => x.DateEnd)
            .ToListAsync();
        public async Task<PeriodeDate> GetDetail(int Id) =>
            await _dbcontext.PeriodeDates.FindAsync(Id);
        public async Task Update(PeriodeDate periodeDate)
        {
            _dbcontext.Entry(periodeDate).State = EntityState.Modified;
            await _dbcontext.SaveChangesAsync();
        }
        public async Task<PeriodeDate> GetLastPeriodeDate() =>
            await _dbcontext.PeriodeDates.OrderByDescending(x => x.Id).Take(1).LastOrDefaultAsync();
    }
}