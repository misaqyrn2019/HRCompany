using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.PeriodeDate
{
    public class UpdatePeriodeDateDto : IPeriodeDateDto
    {
        public int Id { get; set; }
        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public string? Name { get; set; }
        public string? Message { get; set; }
    }
}
