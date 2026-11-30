using HRCompany.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface IVerifyRepository : IGenericRepository<Verify>
    {
        public new Task<List<Verify>> GetAll();
        public new Task<Verify> GetDetail(int Id);
        public new Task<Verify> Add(Verify Verify);
        public new Task<Verify> Update(Verify Verify);
        public new Task Delete(Verify Verify);
    }
}
