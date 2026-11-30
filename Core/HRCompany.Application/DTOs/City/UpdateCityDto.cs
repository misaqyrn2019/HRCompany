using HRCompany.Application.DTOs.Personnel;
using HRCompany.Application.DTOs.Province;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.City
{
    public class UpdateCityDto
    {
        public int Id { get; set; }
        public int? IdProvince { get; set; }
        public string? Name { get; set; }
    }
}
