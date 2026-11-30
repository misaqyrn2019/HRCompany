using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Security;
using HRCompany.Domain.Models;
using HRCompany.Domain.Services;
using HRCompany.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.API.Controllers;

[ApiController]
[Authorize]
[Route("api/workflow")]
public class WorkflowController(
    HRCompanyDbContext db,
    IInOutTimeRepository attendance,
    WorktimeService worktime) : ControllerBase
{
    private const string ReportingLock = "HRCompany:Workflow:Reporting";
    private static readonly DateTime MinimumDate = new(1753, 2, 1);
    private int ActorId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        if (await FindActor() is null)
            return Unauthorized();
        return Ok(await ListRequests(db.WorkflowRequests.Where(x => x.PersonnelId == ActorId)).ToListAsync());
    }

    [HttpGet("inbox")]
    public async Task<IActionResult> GetInbox()
    {
        var actor = await FindActor();
        if (actor is null)
            return Unauthorized();

        var isAdmin = actor.IsAdmin && User.IsInRole("Admin");
        return Ok(await ListRequests(db.WorkflowRequests.Where(x => x.PersonnelId != actor.Id &&
            (x.ManagerId == actor.Id || (isAdmin && x.Status != WorkflowRequestStatus.PendingManager &&
                x.Status != WorkflowRequestStatus.RejectedByManager)))).ToListAsync());
    }

    [HttpPost("requests")]
    public async Task<IActionResult> Submit(CreateRequest input)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        await TransactionLocks.AcquireAsync(db, ReportingLock);
        await LockPersonnel(ActorId);
        var actor = await FindActor();
        if (actor is null)
            return Unauthorized();
        if (actor.ManagerId is not int managerId ||
            !await db.Personnel.AnyAsync(x => x.Id == managerId && x.Enable == true))
            return Conflict(new { error = "برای شما سرپرست فعال تعیین نشده است." });
        if (!await db.Personnel.AnyAsync(x => x.Enable == true && x.IsAdmin && x.Id != managerId && x.Id != actor.Id))
            return Conflict(new { error = "برای تأیید نهایی به ادمینی غیر از متقاضی و سرپرست نیاز است. از ادمین بخواهید سرپرست را بررسی کند." });

        var request = new WorkflowRequest
        {
            PersonnelId = actor.Id,
            ManagerId = managerId,
            Kind = input.Kind,
            Status = WorkflowRequestStatus.PendingManager,
            Description = input.Description.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        if (request.Description.Length == 0 || !SetPeriod(request, input, actor.IdUserRuleNavigation))
            return BadRequest(new { error = "تاریخ، زمان، مقدار یا توضیح درخواست معتبر نیست." });

        var error = await CheckEligibility(request);
        if (error != null)
            return Conflict(new { error });

        db.WorkflowRequests.Add(request);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(await ListRequests(db.WorkflowRequests.Where(x => x.Id == request.Id)).SingleAsync());
    }

    [HttpPost("requests/{id:int}/manager-review")]
    public Task<IActionResult> ManagerReview(int id, ReviewRequest input) => Review(id, input, false);

    [Authorize(Roles = "Admin")]
    [HttpPost("requests/{id:int}/admin-review")]
    public Task<IActionResult> AdminReview(int id, ReviewRequest input) => Review(id, input, true);

    private async Task<IActionResult> Review(int id, ReviewRequest input, bool admin)
    {
        var description = input.Description.Trim();
        if (description.Length == 0)
            return BadRequest(new { error = "توضیح بررسی الزامی است." });

        var personnelId = await db.WorkflowRequests.Where(x => x.Id == id).Select(x => (int?)x.PersonnelId).SingleOrDefaultAsync();
        if (personnelId is null)
            return NotFound();

        await using var transaction = await db.Database.BeginTransactionAsync();
        await LockPersonnel(personnelId.Value);

        var actor = await FindActor();
        if (actor is null)
            return Unauthorized();
        var request = await db.WorkflowRequests.Include(x => x.Personnel).SingleAsync(x => x.Id == id);
        if (request.PersonnelId == actor.Id || (admin ? !actor.IsAdmin || request.ManagerId == actor.Id :
            request.ManagerId != actor.Id || request.Personnel.ManagerId != actor.Id))
            return Forbid();

        var expected = admin ? WorkflowRequestStatus.PendingAdmin : WorkflowRequestStatus.PendingManager;
        if (request.Status != expected)
            return Conflict(new { error = "این درخواست در مرحله بررسی شما نیست." });

        if (admin)
        {
            if (input.Approved == true)
            {
                var error = await CheckEligibility(request);
                if (error != null)
                    return Conflict(new { error });

                if (request.Kind == WorkflowRequestKind.AttendanceCorrection)
                    await attendance.Add(new InOutTime
                    {
                        IdPersonnel = request.PersonnelId,
                        DateTime = request.StartAt,
                        Source = "Admin"
                    });
            }

            request.Status = input.Approved == true ? WorkflowRequestStatus.Approved : WorkflowRequestStatus.RejectedByAdmin;
            request.AdminReviewerId = actor.Id;
            request.AdminDescription = description;
            request.AdminReviewedAt = DateTime.UtcNow;
        }
        else
        {
            request.Status = input.Approved == true ? WorkflowRequestStatus.PendingAdmin : WorkflowRequestStatus.RejectedByManager;
            request.ManagerDescription = description;
            request.ManagerReviewedAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(await ListRequests(db.WorkflowRequests.Where(x => x.Id == id)).SingleAsync());
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("personnel")]
    public async Task<IActionResult> GetPersonnel()
    {
        if ((await FindActor())?.IsAdmin != true)
            return Forbid();
        return Ok(await ListPersonnel(db.Personnel.OrderBy(x => x.Family).ThenBy(x => x.Name).ThenBy(x => x.Id)).ToListAsync());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("personnel")]
    public async Task<IActionResult> AddPersonnel(CreatePersonnel input)
    {
        var userName = input.UserName.Trim();
        var name = input.Name.Trim();
        var family = input.Family.Trim();
        if (name.Length == 0 || family.Length == 0 || userName.Length == 0 || string.IsNullOrWhiteSpace(input.Password))
            return BadRequest(new { error = "نام، نام خانوادگی، نام کاربری و رمز عبور الزامی هستند." });

        await using var transaction = await db.Database.BeginTransactionAsync();
        await TransactionLocks.AcquireAsync(db, ReportingLock);
        if ((await FindActor())?.IsAdmin != true)
            return Forbid();
        if (await db.Personnel.AnyAsync(x => x.UserName == userName))
            return Conflict(new { error = "نام کاربری تکراری است." });
        if (!await ValidManager(input.ManagerId, null))
            return BadRequest(new { error = "سرپرست انتخاب‌شده معتبر نیست." });

        var ruleId = input.IdUserRule;
        if (ruleId.HasValue && !await db.UserRules.AnyAsync(x => x.Id == ruleId.Value))
            return BadRequest(new { error = "قانون کاری انتخاب‌شده معتبر نیست." });

        var personnel = new Personnel
        {
            UserName = userName,
            Name = name,
            Family = family,
            Enable = true,
            ManagerId = input.ManagerId,
            IdUserRule = ruleId,
            CreatedAt = DateTime.Now
        };
        personnel.Password = PersonnelPasswords.Hash(personnel, input.Password);
        db.Personnel.Add(personnel);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(await ListPersonnel(db.Personnel.Where(x => x.Id == personnel.Id)).SingleAsync());
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("personnel/{id:int}/manager")]
    public async Task<IActionResult> AssignManager(int id, AssignManagerRequest input)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        await TransactionLocks.AcquireAsync(db, ReportingLock);
        await LockPersonnel(id);

        if ((await FindActor())?.IsAdmin != true)
            return Forbid();
        var target = await db.Personnel.SingleOrDefaultAsync(x => x.Id == id);
        if (target is null)
            return NotFound();
        if (!await ValidManager(input.ManagerId, id))
            return BadRequest(new { error = "این سرپرست معتبر نیست یا تعیین او چرخه سرپرستی ایجاد می‌کند." });

        if (target.ManagerId != input.ManagerId)
        {
            var pending = db.WorkflowRequests.Where(x => x.PersonnelId == id && x.Status == WorkflowRequestStatus.PendingManager);
            if (input.ManagerId is not int managerId)
            {
                if (await pending.AnyAsync())
                    return Conflict(new { error = "برای درخواست‌های در انتظار بررسی، یک سرپرست جایگزین تعیین کنید." });
            }
            else
            {
                foreach (var request in await pending.ToListAsync())
                    request.ManagerId = managerId;
            }

            target.ManagerId = input.ManagerId;
            await db.SaveChangesAsync();
        }

        await transaction.CommitAsync();
        return Ok(await ListPersonnel(db.Personnel.Where(x => x.Id == id)).SingleAsync());
    }

    private async Task<bool> ValidManager(int? managerId, int? personnelId)
    {
        if (managerId is null)
            return true;

        var chain = await db.Personnel.Select(x => new { x.Id, x.Enable, x.ManagerId, x.IsAdmin }).ToDictionaryAsync(x => x.Id);
        if (!chain.TryGetValue(managerId.Value, out var manager) || manager.Enable != true)
            return false;
        if (!chain.Values.Any(x => x.Enable == true && x.IsAdmin && x.Id != managerId && x.Id != personnelId))
            return false;

        var seen = new HashSet<int>();
        for (var current = managerId; current.HasValue; current = chain[current.Value].ManagerId)
            if (current == personnelId || !seen.Add(current.Value) || !chain.ContainsKey(current.Value))
                return false;

        return true;
    }

    private async Task<string?> CheckEligibility(WorkflowRequest request)
    {
        if (request.Kind == WorkflowRequestKind.ExtraLeave)
        {
            var duplicate = await db.WorkflowRequests.AnyAsync(x => x.Id != request.Id &&
                x.PersonnelId == request.PersonnelId && x.Kind == request.Kind &&
                x.WorkDate == request.WorkDate && x.Minutes == request.Minutes &&
                (x.Status == WorkflowRequestStatus.PendingManager || x.Status == WorkflowRequestStatus.PendingAdmin ||
                 (x.Status == WorkflowRequestStatus.Approved && x.Description == request.Description)));
            return duplicate ? "این درخواست افزایش مرخصی قبلاً ثبت شده است." : null;
        }

        var overlapping = db.WorkflowRequests.Where(x => x.Id != request.Id && x.PersonnelId == request.PersonnelId &&
            x.WorkDate == request.WorkDate && (x.Status == WorkflowRequestStatus.PendingManager ||
                x.Status == WorkflowRequestStatus.PendingAdmin || x.Status == WorkflowRequestStatus.Approved));

        var overlap = request.Kind switch
        {
            WorkflowRequestKind.AttendanceCorrection => await overlapping.AnyAsync(x => x.Kind == request.Kind &&
                (x.Status != WorkflowRequestStatus.Approved || x.StartAt == request.StartAt)),
            WorkflowRequestKind.DailyLeave or WorkflowRequestKind.DailyMission => await overlapping.AnyAsync(x =>
                x.Kind != WorkflowRequestKind.ExtraLeave && x.Kind != WorkflowRequestKind.AttendanceCorrection),
            _ => await overlapping.AnyAsync(x => x.Kind == WorkflowRequestKind.DailyLeave || x.Kind == WorkflowRequestKind.DailyMission ||
                ((x.Kind == WorkflowRequestKind.HourlyLeave || x.Kind == WorkflowRequestKind.HourlyMission) &&
                x.StartAt < request.EndAt && x.EndAt > request.StartAt))
        };

        if (overlap)
            return "برای این بازه درخواست دیگری در انتظار بررسی یا تأییدشده وجود دارد.";

        if (request.Kind is WorkflowRequestKind.AttendanceCorrection or WorkflowRequestKind.HourlyLeave or WorkflowRequestKind.HourlyMission)
        {
            var rule = await db.Personnel.Where(x => x.Id == request.PersonnelId)
                .Select(x => x.IdUserRuleNavigation).SingleAsync();
            if (AttendanceTypeCalculator.GetWorkDate(request.StartAt!.Value, rule) != request.WorkDate ||
                (request.EndAt is DateTime end && AttendanceTypeCalculator.GetWorkDate(end.AddTicks(-1), rule) != request.WorkDate))
                return "شیفت کاری تغییر کرده است. درخواست را براساس روز کاری جدید ثبت کنید.";
        }

        if (!await worktime.CanRequestAsync(request.PersonnelId, request.WorkDate, request.Kind, request.StartAt, request.EndAt))
            return "این درخواست با زمان‌بندی شیفت یا تردد ثبت‌شده مطابقت ندارد.";

        if ((request.Kind is WorkflowRequestKind.DailyLeave or WorkflowRequestKind.HourlyLeave) &&
            request.Minutes > await worktime.AvailableLeaveMinutesAsync(request.PersonnelId, request.WorkDate))
            return "مانده مرخصی برای این درخواست کافی نیست.";

        return null;
    }

    private static bool SetPeriod(WorkflowRequest request, CreateRequest input, UserRule? rule)
    {
        if (!Enum.IsDefined(input.Kind) || input.StartAt is not DateTime start || start < MinimumDate || start.Year > 2100)
            return false;

        request.StartAt = start;
        switch (request.Kind)
        {
            case WorkflowRequestKind.ExtraLeave:
                if (input.EndAt.HasValue || input.Minutes is not (> 0 and <= 44640))
                    return false;
                request.WorkDate = WorktimeService.MonthStart(start);
                request.StartAt = request.WorkDate;
                request.Minutes = input.Minutes;
                return true;

            case WorkflowRequestKind.AttendanceCorrection:
                if (start > DateTime.Now || input.EndAt.HasValue || input.Minutes.HasValue)
                    return false;
                request.WorkDate = AttendanceTypeCalculator.GetWorkDate(start, rule);
                break;

            case WorkflowRequestKind.DailyLeave:
            case WorkflowRequestKind.DailyMission:
                if (start != start.Date ||
                    (input.EndAt.HasValue && input.EndAt != start) || input.Minutes.HasValue)
                    return false;
                request.WorkDate = start;
                request.EndAt = start;
                request.Minutes = WorktimeService.LeaveDayMinutes;
                break;

            case WorkflowRequestKind.HourlyLeave:
            case WorkflowRequestKind.HourlyMission:
                if (input.EndAt is not DateTime end || end <= start ||
                    start.Ticks % TimeSpan.TicksPerMinute != 0 || end.Ticks % TimeSpan.TicksPerMinute != 0 ||
                    end - start > TimeSpan.FromDays(1) || input.Minutes.HasValue)
                    return false;
                request.WorkDate = AttendanceTypeCalculator.GetWorkDate(start, rule);
                if (request.WorkDate != AttendanceTypeCalculator.GetWorkDate(end.AddTicks(-1), rule))
                    return false;

                request.EndAt = end;
                request.Minutes = (int)(end - start).TotalMinutes;
                break;
        }

        return !input.WorkDate.HasValue || request.WorkDate == input.WorkDate.Value.Date;
    }

    private Task LockPersonnel(int id) => TransactionLocks.AcquireAsync(db, $"HRCompany:InOutTime:{id}");

    private Task<Personnel?> FindActor() => db.Personnel.AsNoTracking().Include(x => x.IdUserRuleNavigation)
        .SingleOrDefaultAsync(x => x.Id == ActorId && x.Enable == true);

    private static IQueryable<RequestView> ListRequests(IQueryable<WorkflowRequest> query) =>
        query.OrderByDescending(x => x.Id).Select(x => new RequestView(
            x.Id, x.PersonnelId, x.Personnel.Name, x.Personnel.Family, x.ManagerId, x.AdminReviewerId,
            x.Kind, x.Status, x.WorkDate, x.StartAt, x.EndAt, x.Minutes, x.Description, x.CreatedAt,
            x.ManagerReviewedAt, x.ManagerDescription, x.AdminReviewedAt, x.AdminDescription));

    private static IQueryable<PersonnelView> ListPersonnel(IQueryable<Personnel> query) =>
        query.Select(x => new PersonnelView(x.Id, ((x.Name ?? "") + " " + (x.Family ?? "")).Trim(), x.UserName, x.ManagerId,
            x.IdUserRule, x.IsAdmin, x.Enable));

    public record CreateRequest(WorkflowRequestKind Kind, DateTime? StartAt, DateTime? EndAt, DateTime? WorkDate,
        int? Minutes, [Required, MaxLength(1000)] string Description);
    public record ReviewRequest([Required] bool? Approved, [Required, MaxLength(1000)] string Description);
    public record AssignManagerRequest(int? ManagerId);
    public record CreatePersonnel([Required, MaxLength(50)] string Name, [Required, MaxLength(50)] string Family,
        [Required, MaxLength(50)] string UserName, [Required, MaxLength(128)] string Password, int? ManagerId, int? IdUserRule);
    public record PersonnelView(int Id, string Name, string? UserName, int? ManagerId, int? IdUserRule, bool IsAdmin, bool? Enable);
    public record RequestView(int Id, int PersonnelId, string? Name, string? Family, int ManagerId, int? AdminReviewerId,
        WorkflowRequestKind Kind, WorkflowRequestStatus Status, DateTime WorkDate, DateTime? StartAt, DateTime? EndAt,
        int? Minutes, string Description, DateTime CreatedAt, DateTime? ManagerReviewedAt, string? ManagerDescription,
        DateTime? AdminReviewedAt, string? AdminDescription)
    {
        public string PersonnelName => $"{Name} {Family}".Trim();
    }
}
