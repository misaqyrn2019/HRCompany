using HRCompany.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface IGroupRepository: IGenericRepository<Group>
    {
        public new Task<List<Group>> GetAll();
        public new Task<Group> GetDetail(int Id);
        public new Task<Group> Add(Group Group);
        public new Task<Group> Update(Group Group);
        public new Task Delete(Group Group);
    }
}
