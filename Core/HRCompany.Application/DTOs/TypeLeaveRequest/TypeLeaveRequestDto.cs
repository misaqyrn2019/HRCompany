using HRCompany.Application.DTOs.Personnel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.TypeLeaveRequest
{
    public partial class TypeLeaveRequestDto : ITypeLeaveRequestDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
    }
}
