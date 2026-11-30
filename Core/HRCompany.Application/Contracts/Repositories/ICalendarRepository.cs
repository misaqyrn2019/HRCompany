using HRCompany.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface ICalendarRepository : IGenericRepository<Calendar>
    {
        public new Task<List<Calendar>> GetAll();
        public Task<List<Calendar>> WithDateFilter(DateTime FromDate, DateTime ToDate);
        public new Task<Calendar> GetDetail(int Id);
        public new Task<Calendar> Add(Calendar Calendar);
        public new Task<Calendar> Update(Calendar Calendar);
        public new Task Delete(Calendar Calendar);
    }
}
