using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Domain.Models
{
    [Table("LeaveRequestApproval")]
    public partial class LeaveRequestApproval
    {
        [Key]
        public int Id { get; set; }
        public int? LeaveRequestId { get; set; }
        public int? VerifyStepId { get; set; }
        public int? ApproverId { get; set; }
        public int? Status { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ActionDate { get; set; }
        public string? Description { get; set; }
        public bool? IsCurrent { get; set; }

        [ForeignKey("ApproverId")]
        [InverseProperty("LeaveRequestApprovals")]
        public virtual Personnel? Approver { get; set; }
        [ForeignKey("LeaveRequestId")]
        [InverseProperty("LeaveRequestApprovals")]
        public virtual LeaveRequest? LeaveRequest { get; set; }
        [ForeignKey("VerifyStepId")]
        [InverseProperty("LeaveRequestApprovals")]
        public virtual Verify? VerifyStep { get; set; }
    }
}
