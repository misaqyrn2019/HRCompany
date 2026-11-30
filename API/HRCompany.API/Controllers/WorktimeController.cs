using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HRCompany.Domain.Models;
using HRCompany.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.API.Controllers;

[ApiController, Authorize, Route("api/worktime")]
public class WorktimeController(HRCompanyDbContext db, WorktimeService worktime) : ControllerBase
{
    int ActorId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    static bool ValidDate(DateTime date) => date.Year is >= 1900 and <= 2100;
    Task<Personnel?> Actor() => db.Personnel.AsNoTracking().SingleOrDefaultAsync(x => x.Id == ActorId && x.Enable == true);

    [HttpGet("days")]
    public async Task<IActionResult> Days(DateTime from, DateTime to, int? personnelId = null)
    {
        if (!ValidDate(from) || !ValidDate(to) || from.Date > to.Date || (to.Date - from.Date).Days > 92)
            return BadRequest(new { error = "بازهٔ تاریخ باید بین یک تا ۹۳ روز باشد." });
        var actor = await Actor();
        if (actor == null) return Unauthorized();
        var id = personnelId ?? actor.Id;
        if (id != actor.Id)
        {
            if (!actor.IsAdmin || !User.IsInRole("Admin")) return Forbid();
            if (!await db.Personnel.AnyAsync(x => x.Id == id)) return NotFound();
        }
        return Ok(await worktime.DaysAsync(id, from.Date, to.Date));
    }

    [HttpGet("balance")]
    public async Task<IActionResult> Balance(DateTime date)
    {
        if (!ValidDate(date)) return BadRequest();
        return await Actor() == null ? Unauthorized() : Ok(await worktime.BalanceAsync(ActorId, date.Date));
    }

    [HttpGet("policy")]
    public async Task<IActionResult> Policy(DateTime date)
    {
        if (!ValidDate(date)) return BadRequest();
        return await Actor() == null ? Unauthorized() : Ok(await worktime.PolicyAsync(date.Date));
    }

    public record MonthlyPolicy(
        [Range(0, 44640)] int MonthlyLeaveMinutes,
        [Range(0, 44640)] int OvertimeLimitMinutes,
        [Range(0, 720)] int FlexMinutes,
        [Range(1, 1439)] int DailyWorkMinutes,
        [Range(1, 1439)] int WednesdayWorkMinutes,
        [Range(0, 44640)] int MonthlyRegularMinutes);

    [HttpPut("policy"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> SetPolicy(DateTime date, MonthlyPolicy input)
    {
        if (!ValidDate(date)) return BadRequest();
        if ((await Actor())?.IsAdmin != true) return Forbid();
        var month = WorktimeService.MonthStart(date);
        await using var tx = await db.Database.BeginTransactionAsync();
        await TransactionLocks.AcquireAsync(db, $"HRCompany:Policy:{month:yyyyMMdd}");
        var policy = await db.LeavePolicies.SingleOrDefaultAsync(x => x.MonthStart == month);
        if (policy == null)
        {
            policy = new LeavePolicy { MonthStart = month };
            db.LeavePolicies.Add(policy);
        }
        policy.MonthlyLeaveMinutes = input.MonthlyLeaveMinutes;
        policy.OvertimeLimitMinutes = input.OvertimeLimitMinutes;
        policy.FlexMinutes = input.FlexMinutes;
        policy.DailyWorkMinutes = input.DailyWorkMinutes;
        policy.WednesdayWorkMinutes = input.WednesdayWorkMinutes;
        policy.MonthlyRegularMinutes = input.MonthlyRegularMinutes;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok(policy);
    }
}
