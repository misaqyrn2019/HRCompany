using Microsoft.EntityFrameworkCore;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Domain.Models;

namespace HRCompany.Persistence.Repositories
{
    public class VerifyRepository :
        GenericRepository<Verify>, IVerifyRepository
    {
        private readonly HRCompanyDbContext _context;

        public VerifyRepository(HRCompanyDbContext context) : 
            base(context)
        {
            _context = context;
        }

        async Task<List<Verify>> IVerifyRepository.GetAll() =>
            await _context.Verifies.ToListAsync();

        async Task<Verify> IVerifyRepository.GetDetail(int Id) =>
            await _context.Verifies.FindAsync(Id);

        async Task<Verify> IVerifyRepository.Update(Verify Verify)
        {
            _context.Entry(Verify).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Verify;
        }

        async Task IVerifyRepository.Delete(Verify Verify)
        {
            _context.Entry(Verify).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
        }

        async Task<Verify> IVerifyRepository.Add(Verify Verify)
        {
            _context.Entry(Verify).State = EntityState.Added;
            await _context.SaveChangesAsync();

            return Verify;
        }
    }
}
