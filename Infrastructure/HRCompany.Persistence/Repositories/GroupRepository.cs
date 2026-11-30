using Microsoft.EntityFrameworkCore;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Domain.Models;

namespace HRCompany.Persistence.Repositories
{
    public class GroupRepository :
        GenericRepository<Group>, IGroupRepository
    {
        private readonly HRCompanyDbContext _context;

        public GroupRepository(HRCompanyDbContext context) : 
            base(context)
        {
            _context = context;
        }

        async Task<List<Group>> IGroupRepository.GetAll() =>
            await _context.Groups.ToListAsync();

        async Task<Group> IGroupRepository.GetDetail(int Id) =>
            await _context.Groups.FindAsync(Id);

        async Task<Group> IGroupRepository.Update(Group Group)
        {
            _context.Entry(Group).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Group;
        }

        async Task IGroupRepository.Delete(Group Group)
        {
            _context.Entry(Group).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
        }

        async Task<Group> IGroupRepository.Add(Group Group)
        {
            _context.Entry(Group).State = EntityState.Added;
            await _context.SaveChangesAsync();

            return Group;
        }
    }
}
