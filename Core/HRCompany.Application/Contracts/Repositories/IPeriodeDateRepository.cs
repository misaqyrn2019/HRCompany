using HRCompany.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface IPeriodeDateRepository : IGenericRepository<PeriodeDate>
    {
        public new Task<List<PeriodeDate>> GetAll();
        public new Task<PeriodeDate> GetDetail(int Id);
        public Task<PeriodeDate> GetLastPeriodeDate();
        public new Task<PeriodeDate> Add(PeriodeDate periodeDate);
        public new Task Update(PeriodeDate periodeDate);
        public new Task Delete(int Id);
    }
}
