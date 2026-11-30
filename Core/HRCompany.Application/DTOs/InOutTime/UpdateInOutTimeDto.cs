using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.InOutTime
{
    public class UpdateInOutTimeDto
    {
        public long Id { get; set; }
        public int? IdPersonnel { get; set; }
        public DateTime? DateTime { get; set; }
        public bool Type { get; set; }
        public string? Source { get; set; }
    }
}
