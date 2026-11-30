using HRCompany.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface ICityRepository : IGenericRepository<City>
    {
        public new Task<List<City>> GetAll();
        public new Task<City> GetDetail(int Id);
        public new Task<City> Add(City City);
        public new Task<City> Update(City City);
        public new Task Delete(City City);
    }
}
