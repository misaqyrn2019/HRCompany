using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    [Table("InOutTime")]
    public partial class InOutTime
    {
        [Key]
        public long Id { get; set; }
        public int? IdPersonnel { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? DateTime { get; set; }
        public bool? Type { get; set; }
        [StringLength(30)]
        public string? Source { get; set; }

        [ForeignKey("IdPersonnel")]
        [InverseProperty("InOutTimes")]
        public virtual Personnel? IdPersonnelNavigation { get; set; }
    }
}
