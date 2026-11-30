using HRCompany.Application.DTOs.Personnel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.Group
{
    public partial class GroupDto : IGroupDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
