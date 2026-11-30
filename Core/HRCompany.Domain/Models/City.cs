using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    [Table("City")]
    public partial class City
    {
        public City()
        {
            LeaveRequests = new HashSet<LeaveRequest>();
            Personnel = new HashSet<Personnel>();
        }

        [Key]
        public int Id { get; set; }
        public int? IdProvince { get; set; }
        [StringLength(50)]
        public string? Name { get; set; }

        [ForeignKey("IdProvince")]
        [InverseProperty("Cities")]
        public virtual Province? IdProvinceNavigation { get; set; }
        [InverseProperty("IdCityNavigation")]
        public virtual ICollection<LeaveRequest> LeaveRequests { get; set; }
        [InverseProperty("IdCityNavigation")]
        public virtual ICollection<Personnel> Personnel { get; set; }
    }
}
