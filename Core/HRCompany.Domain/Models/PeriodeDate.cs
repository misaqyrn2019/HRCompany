using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    [Table("PeriodeDate")]
    public partial class PeriodeDate
    {
        [Key]
        public int Id { get; set; }
        [Column(TypeName = "date")]
        public DateTime? DateStart { get; set; }
        [Column(TypeName = "date")]
        public DateTime? DateEnd { get; set; }
        [StringLength(50)]
        public string? Name { get; set; }
        public string? Message { get; set; }
    }
}
