using Microsoft.EntityFrameworkCore;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Domain.Models;

namespace HRCompany.Persistence.Repositories
{
    public class CalendarRepository :
        GenericRepository<Calendar>, ICalendarRepository
    {
        private readonly HRCompanyDbContext _context;

        public CalendarRepository(HRCompanyDbContext context) :
            base(context)
        {
            _context = context;
        }

        async Task<List<Calendar>> ICalendarRepository.GetAll() =>
            await _context.Calendars.ToListAsync();

        async Task<Calendar> ICalendarRepository.GetDetail(int Id)
        {
            var query = await _context.Calendars.FindAsync(Id);
            return query;
        }

        async Task<Calendar> ICalendarRepository.Update(Calendar Calendar)
        {
            _context.Entry(Calendar).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Calendar;
        }

        async Task ICalendarRepository.Delete(Calendar Calendar)
        {
            _context.Entry(Calendar).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
        }

        async Task<Calendar> ICalendarRepository.Add(Calendar Calendar)
        {
            _context.Entry(Calendar).State = EntityState.Added;
            await _context.SaveChangesAsync();

            return Calendar;
        }
        async Task<List<Calendar>> ICalendarRepository.WithDateFilter(DateTime FromDate,DateTime ToDate)
        {
            var query = await _context.Calendars
                .Where(x => x.DateTime >= FromDate && x.DateTime <= ToDate)
                .ToListAsync();
            return query;
        }
    }
}
