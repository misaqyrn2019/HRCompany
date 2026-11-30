using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    [Table("LeaveRequest")]
    public partial class LeaveRequest
    {
        public LeaveRequest()
        {
            LeaveRequestApprovals = new HashSet<LeaveRequestApproval>();
        }

        [Key]
        public int Id { get; set; }
        public int? IdPersonnel { get; set; }
        public int? IdType { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? FromDateTime { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ToDateTime { get; set; }
        public bool? IsFullDay { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public int? IdCity { get; set; }

        [ForeignKey("IdCity")]
        [InverseProperty("LeaveRequests")]
        public virtual City? IdCityNavigation { get; set; }
        [ForeignKey("IdPersonnel")]
        [InverseProperty("LeaveRequests")]
        public virtual Personnel? IdPersonnelNavigation { get; set; }
        [ForeignKey("IdType")]
        [InverseProperty("LeaveRequests")]
        public virtual TypeLeaveRequest? IdTypeNavigation { get; set; }
        [InverseProperty("LeaveRequest")]
        public virtual ICollection<LeaveRequestApproval> LeaveRequestApprovals { get; set; }
    }
}
