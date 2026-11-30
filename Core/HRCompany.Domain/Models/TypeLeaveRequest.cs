using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    [Table("TypeLeaveRequest")]
    public partial class TypeLeaveRequest
    {
        public TypeLeaveRequest()
        {
            LeaveRequests = new HashSet<LeaveRequest>();
        }

        [Key]
        public int Id { get; set; }
        [StringLength(50)]
        public string? Title { get; set; }

        [InverseProperty("IdTypeNavigation")]
        public virtual ICollection<LeaveRequest> LeaveRequests { get; set; }
    }
}
