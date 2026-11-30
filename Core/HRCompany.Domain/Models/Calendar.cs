using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    [Table("Calendar")]
    public partial class Calendar
    {
        [Key]
        public int Id { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? DateTime { get; set; }
        public bool? IsHoliday { get; set; }
        public bool? IsOvertime { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
    }
}
