using Microsoft.EntityFrameworkCore;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Domain.Models;

namespace HRCompany.Persistence.Repositories
{
    public class TypeLeaveRequestRepository :
        GenericRepository<TypeLeaveRequest>, ITypeLeaveRequestRepository
    {
        private readonly HRCompanyDbContext _context;

        public TypeLeaveRequestRepository(HRCompanyDbContext context) :
            base(context)
        {
            _context = context;
        }

        async Task<List<TypeLeaveRequest>> ITypeLeaveRequestRepository.GetAll() =>
            await _context.TypeLeaveRequests.ToListAsync();

        async Task<TypeLeaveRequest> ITypeLeaveRequestRepository.GetDetail(int Id) =>
            await _context.TypeLeaveRequests.FindAsync(Id);

        async Task<TypeLeaveRequest> ITypeLeaveRequestRepository.Update(TypeLeaveRequest TypeLeaveRequest)
        {
            _context.Entry(TypeLeaveRequest).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return TypeLeaveRequest;
        }

        async Task ITypeLeaveRequestRepository.Delete(TypeLeaveRequest TypeLeaveRequest)
        {
            _context.Entry(TypeLeaveRequest).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
        }

        async Task<TypeLeaveRequest> ITypeLeaveRequestRepository.Add(TypeLeaveRequest TypeLeaveRequest)
        {
            _context.Entry(TypeLeaveRequest).State = EntityState.Added;
            await _context.SaveChangesAsync();

            return TypeLeaveRequest;
        }
    }
}
