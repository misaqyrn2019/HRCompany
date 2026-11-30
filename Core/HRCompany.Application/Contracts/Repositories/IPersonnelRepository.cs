using HRCompany.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface IPersonnelRepository : IGenericRepository<Personnel>
    {
        public Task<Personnel> GetDetail(string UserName);
        public Task<List<PersonnelOption>> GetOptions();
    }

    public record PersonnelOption(int Id, string Name, string? UserName, bool Enabled);
}
