using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetDetail(int Id);
        Task<IReadOnlyList<T>> GetAll();
        Task<bool> Exist(int Id);
        Task<T> Add(T entity);
        Task<T> Update(T entity);
        Task Delete(T entity);
    }
}
