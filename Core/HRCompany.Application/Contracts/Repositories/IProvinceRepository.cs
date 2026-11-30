using HRCompany.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface IProvinceRepository : IGenericRepository<Province>
    {
        public new Task<List<Province>> GetAll();
        public new Task<Province> GetDetail(int Id);
        public new Task<Province> Add(Province province);
        public new Task<Province> Update(Province province);
        public new Task Delete(Province province);
    }
}
