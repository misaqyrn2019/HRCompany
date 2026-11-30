using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    [Table("Group")]
    public partial class Group
    {
        public Group()
        {
            Personnel = new HashSet<Personnel>();
        }

        [Key]
        public int Id { get; set; }
        [StringLength(50)]
        public string? Name { get; set; }

        [InverseProperty("IdGroupNavigation")]
        public virtual ICollection<Personnel> Personnel { get; set; }
    }
}
