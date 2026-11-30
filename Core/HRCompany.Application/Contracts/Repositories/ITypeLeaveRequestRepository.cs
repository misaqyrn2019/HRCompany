using HRCompany.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface ITypeLeaveRequestRepository : IGenericRepository<TypeLeaveRequest>
    {
        public new Task<List<TypeLeaveRequest>> GetAll();
        public new Task<TypeLeaveRequest> GetDetail(int Id);
        public new Task<TypeLeaveRequest> Add(TypeLeaveRequest Group);
        public new Task<TypeLeaveRequest> Update(TypeLeaveRequest Group);
        public new Task Delete(TypeLeaveRequest Group);
    }
}
