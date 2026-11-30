using HRCompany.Application.DTOs.Personnel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.Verify
{
    public partial class CreateVerifyDto
    {
        public string? Title { get; set; }
        public int Levels { get; set; }
    }
}
