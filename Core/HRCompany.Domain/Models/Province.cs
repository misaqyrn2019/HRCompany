using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    [Table("Province")]
    public partial class Province
    {
        public Province()
        {
            Cities = new HashSet<City>();
        }

        [Key]
        public int Id { get; set; }
        [StringLength(50)]
        public string? Name { get; set; }

        [InverseProperty("IdProvinceNavigation")]
        public virtual ICollection<City> Cities { get; set; }
    }
}
