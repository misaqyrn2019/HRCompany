using System.Security.Claims;
using HRCompany.Persistence;
using Microsoft.EntityFrameworkCore;
using HRCompany.Application.DTOs.InOutTime;
using HRCompany.Application.Features.InOutTime.Requests.Commands;
using HRCompany.Application.Features.InOutTime.Requests.Queries;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Domain.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRCompany.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class InOutTimeController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IPersonnelRepository _personnelRepository;

        public InOutTimeController(IMediator mediator, IPersonnelRepository personnelRepository)
        {
            _mediator = mediator;
            _personnelRepository = personnelRepository;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentPersonnel([FromServices] HRCompanyDbContext db)
        {
            var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var personnel = await _personnelRepository.GetDetail(id);
            if (personnel?.Enable != true)
                return Unauthorized();

            var now = DateTime.Now;
            return Ok(new
            {
                id = personnel.Id,
                name = $"{personnel.Name} {personnel.Family}".Trim(),
                isAdmin = User.IsInRole("Admin"),
                isManager = await db.Personnel.AnyAsync(x => x.ManagerId == id && x.Enable == true),
                today = now.Date,
                todayWorkDate = AttendanceTypeCalculator.GetWorkDate(now, personnel.IdUserRuleNavigation),
                timeStart = personnel.IdUserRuleNavigation?.TimeStart,
                timeEnd = personnel.IdUserRuleNavigation?.TimeEnd
            });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<List<InOutTimeDto>> GetAll() =>
            await _mediator.Send(new GetInOutTimeListRequest());

        [HttpGet("personnel")]
        [Authorize(Roles = "Admin")]
        public Task<List<PersonnelOption>> GetPersonnelOptions() => _personnelRepository.GetOptions();

        [HttpGet("workdays")]
        public async Task<ActionResult<List<InOutTimeDto>>> GetWorkdays(
            [FromQuery] DateTime from, [FromQuery] DateTime to,
            [FromQuery] bool allPersonnel = false, [FromQuery] int? personnelId = null)
        {
            if (allPersonnel && !User.IsInRole("Admin"))
                return Forbid();

            if (from.Date < new DateTime(1753, 1, 1) || to.Date > DateTime.Today ||
                from.Date > to.Date || (to.Date - from.Date).Days > 92 || personnelId <= 0)
                return BadRequest("بازهٔ روز کاری معتبر نیست. بازه باید حداکثر ۹۳ روز و تا امروز باشد.");

            return Ok(await _mediator.Send(new GetInOutTimeListRequest
            {
                FromWorkDate = from.Date,
                ToWorkDate = to.Date,
                PersonnelId = allPersonnel ? personnelId : int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
            }));
        }

        [HttpGet("mine")]
        public async Task<ActionResult<List<InOutTimeDto>>> GetMine([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            if (endDate < startDate)
                return BadRequest("تاریخ پایان باید پس از تاریخ شروع باشد.");

            var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _mediator.Send(new GetInOutTimeWithDateAndPersonnelRequest
            {
                StartDate = startDate,
                EndDate = endDate,
                IdPersonnel = id
            }));
        }

        [HttpGet("InOutTimeWithDateAndPersonnel/{StartDate}/{EndDate}/{UserName}/{IdPersonnel}")]
        [Authorize(Roles = "Admin")]
        public async Task<List<InOutTimeDto>> InOutTimeWithDateAndPersonnel(DateTime StartDate, DateTime EndDate, string UserName, int IdPersonnel) =>
            await _mediator.Send(new GetInOutTimeWithDateAndPersonnelRequest { StartDate = StartDate, EndDate = EndDate, UserName = UserName, IdPersonnel = IdPersonnel });

        [HttpGet("GetDetail/{Id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<InOutTimeDto>> GetDetail(long Id)
        {
            var record = await _mediator.Send(new GetInOutTimeDetailRequest { Id = Id });
            return record is null ? NotFound() : Ok(record);
        }

        [HttpPost]
        public async Task<CreateInOutTimeDto> Create([FromBody] CreateInOutTimeDto createInOutTimeDto)
        {
            createInOutTimeDto.IdPersonnel = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            createInOutTimeDto.Source = "Web";
            return await _mediator.Send(new CreateInOutTimeCommandRequest { createInOutTimeDto = createInOutTimeDto });
        }

        [HttpPost("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<CreateInOutTimeDto> CreateCorrection([FromBody] CreateInOutTimeDto createInOutTimeDto)
        {
            createInOutTimeDto.Source = "Admin";
            return await _mediator.Send(new CreateInOutTimeCommandRequest { createInOutTimeDto = createInOutTimeDto });
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<UpdateInOutTimeDto> Update([FromBody] UpdateInOutTimeDto updateInOutTimeDto) =>
            await _mediator.Send(new UpdateInOutTimeCommandRequest { updateInOutTimeDto = updateInOutTimeDto });

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<DeleteInOutTimeDto> Delete([FromBody] DeleteInOutTimeDto deleteInOutTimeDto) =>
            await _mediator.Send(new DeleteInOutTimeCommandRequest { deleteInOutTimeDto = deleteInOutTimeDto });
    }
}
