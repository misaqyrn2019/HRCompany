using Microsoft.EntityFrameworkCore;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Domain.Models;

namespace HRCompany.Persistence.Repositories
{
    public class ProvinceRepository :
        GenericRepository<Province>, IProvinceRepository
    {
        private readonly HRCompanyDbContext _context;

        public ProvinceRepository(HRCompanyDbContext context) : 
            base(context)
        {
            _context = context;
        }

        async Task<List<Province>> IProvinceRepository.GetAll() =>
            await _context.Provinces.ToListAsync();

        async Task<Province> IProvinceRepository.GetDetail(int Id) =>
            await _context.Provinces.FindAsync(Id);

        async Task<Province> IProvinceRepository.Update(Province province)
        {
            _context.Entry(province).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return province;
        }

        async Task IProvinceRepository.Delete(Province province)
        {
            _context.Entry(province).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
        }

        async Task<Province> IProvinceRepository.Add(Province province)
        {
            _context.Entry(province).State = EntityState.Added;
            await _context.SaveChangesAsync();

            return province;
        }
    }
}
