using HRCompany.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface IInOutTimeRepository : IGenericRepository<InOutTime>
    {
        public new Task<List<InOutTime>> GetAll();
        public Task<List<InOutTime>> GetWorkdays(DateTime from, DateTime to, int? personnelId);
        public Task<InOutTime> GetDetail(long Id);
        public Task<List<InOutTime>> GetPersonnelWithDate(DateTime StartDate, DateTime EndDate, int IdPersonnel, string UserName);
        public new Task<InOutTime> Add(InOutTime province);
        public new Task<InOutTime> Update(InOutTime province);
        public new Task Delete(InOutTime province);
    }
}
