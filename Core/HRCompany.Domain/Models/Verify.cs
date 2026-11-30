using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    [Table("Verify")]
    public partial class Verify
    {
        public Verify()
        {
            LeaveRequestApprovals = new HashSet<LeaveRequestApproval>();
        }

        [Key]
        public int Id { get; set; }
        [StringLength(50)]
        public string? Title { get; set; }
        public int? Levels { get; set; }

        [InverseProperty("VerifyStep")]
        public virtual ICollection<LeaveRequestApproval> LeaveRequestApprovals { get; set; }
    }
}
