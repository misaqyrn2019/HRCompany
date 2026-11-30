using HRCompany.Application.DTOs.Personnel;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRCompany.Application.DTOs.InOutTime
{
    public class CreateInOutTimeDto
    {
        public long Id { get; set; }
        public int? IdPersonnel { get; set; }
        public DateTime? DateTime { get; set; }
        public bool Type { get; set; }
        public string? Source { get; set; }
    }
}
