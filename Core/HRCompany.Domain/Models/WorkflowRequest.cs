using System.ComponentModel.DataAnnotations;

namespace HRCompany.Domain.Models;

public enum WorkflowRequestKind
{
    AttendanceCorrection = 1,
    DailyLeave,
    HourlyLeave,
    DailyMission,
    HourlyMission,
    ExtraLeave
}

public enum WorkflowRequestStatus
{
    PendingManager = 1,
    PendingAdmin,
    Approved,
    RejectedByManager,
    RejectedByAdmin
}

public class WorkflowRequest
{
    public int Id { get; set; }
    public int PersonnelId { get; set; }
    public Personnel Personnel { get; set; } = null!;
    public int ManagerId { get; set; }
    public int? AdminReviewerId { get; set; }
    public WorkflowRequestKind Kind { get; set; }
    public WorkflowRequestStatus Status { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "date")]
    public DateTime WorkDate { get; set; }
    public DateTime? StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    public int? Minutes { get; set; }
    [MaxLength(1000)]
    public string Description { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime? ManagerReviewedAt { get; set; }
    public DateTime? AdminReviewedAt { get; set; }
    [MaxLength(1000)]
    public string? ManagerDescription { get; set; }
    [MaxLength(1000)]
    public string? AdminDescription { get; set; }
}

public class LeavePolicy
{
    public DateTime MonthStart { get; set; }
    public int MonthlyLeaveMinutes { get; set; }
    public int OvertimeLimitMinutes { get; set; }
    public int FlexMinutes { get; set; } = 60;
    public int DailyWorkMinutes { get; set; } = 540;
    public int WednesdayWorkMinutes { get; set; } = 480;
    public int MonthlyRegularMinutes { get; set; } = 10560;
}
