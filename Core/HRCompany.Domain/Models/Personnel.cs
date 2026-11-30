using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    public partial class Personnel
    {
        public Personnel()
        {
            InOutTimes = new HashSet<InOutTime>();
            LeaveRequestApprovals = new HashSet<LeaveRequestApproval>();
            LeaveRequests = new HashSet<LeaveRequest>();
            RefreshTokens = new HashSet<RefreshToken>();
        }

        [Key]
        public int Id { get; set; }
        [StringLength(50)]
        public string? Name { get; set; }
        [StringLength(50)]
        public string? Family { get; set; }
        [Column(TypeName = "date")]
        public DateTime? Bithday { get; set; }
        [StringLength(50)]
        public string? FatherName { get; set; }
        public int? IdCity { get; set; }
        [StringLength(300)]
        public string? Address { get; set; }
        [StringLength(500)]
        public string? Password { get; set; }
        public long? CodePersonnel { get; set; }
        [StringLength(50)]
        public string? UserName { get; set; }
        public string? Description { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? DateCreated { get; set; }
        public int? IdGroup { get; set; }
        public bool? Enable { get; set; }
        public bool IsAdmin { get; set; }
        public int? ManagerId { get; set; }
        public int? IdUserRule { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedAt { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedAt { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedBy { get; set; }

        [ForeignKey("IdCity")]
        [InverseProperty("Personnel")]
        public virtual City? IdCityNavigation { get; set; }
        [ForeignKey("IdGroup")]
        [InverseProperty("Personnel")]
        public virtual Group? IdGroupNavigation { get; set; }
        [ForeignKey("IdUserRule")]
        [InverseProperty("Personnel")]
        public virtual UserRule? IdUserRuleNavigation { get; set; }
        [InverseProperty("IdPersonnelNavigation")]
        public virtual ICollection<InOutTime> InOutTimes { get; set; }
        [InverseProperty("Approver")]
        public virtual ICollection<LeaveRequestApproval> LeaveRequestApprovals { get; set; }
        [InverseProperty("IdPersonnelNavigation")]
        public virtual ICollection<LeaveRequest> LeaveRequests { get; set; }
        [InverseProperty("User")]
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; }
    }
}
