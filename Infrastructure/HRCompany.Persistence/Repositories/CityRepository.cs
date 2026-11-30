using Microsoft.EntityFrameworkCore;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Domain.Models;

namespace HRCompany.Persistence.Repositories
{
    public class CityRepository :
        GenericRepository<City>, ICityRepository
    {
        private readonly HRCompanyDbContext _context;

        public CityRepository(HRCompanyDbContext context) : 
            base(context)
        {
            _context = context;
        }

        async Task<List<City>> ICityRepository.GetAll()
        {
            var query = await _context.Cities
                .Include(x => x.IdProvinceNavigation)
                .ToListAsync();
            return query;
        }

        async Task<City> ICityRepository.GetDetail(int Id)
        {
            var query = await _context.Cities.Where(x => x.Id == Id)
                .Include(x => x.IdProvinceNavigation)
                .FirstOrDefaultAsync();
            return query;
        }

        async Task<City> ICityRepository.Update(City City)
        {
            _context.Entry(City).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return City;
        }

        async Task ICityRepository.Delete(City City)
        {
            _context.Entry(City).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
        }

        async Task<City> ICityRepository.Add(City City)
        {
            _context.Entry(City).State = EntityState.Added;
            await _context.SaveChangesAsync();

            return City;
        }
    }
}
