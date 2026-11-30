using HRCompany.Application.DTOs.Personnel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.Login
{
    public class RefreshTokenDto
    {
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
