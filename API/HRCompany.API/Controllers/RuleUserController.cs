using HRCompany.Application.DTOs.UserRule;
using HRCompany.Application.Features.Province.Requests.Commands;
using HRCompany.Application.Features.UserRule.Requests.Commands;
using HRCompany.Application.Features.UserRule.Requests.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HRCompany.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class RuleUserController : ControllerBase
    {
        IMediator _mediator;
        public RuleUserController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<List<UserRuleDto>> GetAll() =>
            await _mediator.Send(new GetUserRuleListRequest());

        [HttpGet("GetRuleByUserName/{UserName}")]
        public async Task<UserRuleDto> GetRuleByUserName(string UserName) =>
            await _mediator.Send(new GetRuleByUserNameRequest(UserName));

        [HttpGet("GetRuleByName/{RuleName}")]
        public async Task<UserRuleDto> GetRuleByName(string RuleName) =>
            await _mediator.Send(new GetRuleByNameRequest(RuleName));


        [HttpPost]
        public async Task<Unit> SaveUserRule(CreateUserRuleDto2 userRule)
        {
            CreateUserRuleDto obj = new()
            {
                RuleName = userRule.RuleName,
                TimeStart = userRule.TimeStart?.TimeOfDay,
                TimeEnd = userRule.TimeEnd?.TimeOfDay,
                HourDifferently = userRule.HourDifferently?.TimeOfDay,
                MinutesDifferently = userRule.MinutesDifferently?.TimeOfDay,
                MinutesLeave = userRule.MinutesLeave?.TimeOfDay,
                OverTime = userRule.OverTime,
                ThursdayOverTime = userRule.ThursdayOverTime,
                FridayOverTime = userRule.FridayOverTime,
                AttendanceonThursday = userRule.AttendanceonThursday,
                AttendanceonFriday = userRule.AttendanceonFriday,
                IsHolidayIfMission = userRule.IsHolidayIfMission,
                Time = userRule.Time?.TimeOfDay,
                IsHolidayIfMissionFromDate = userRule.IsHolidayIfMissionFromDate,
                IsHolidayIfMissionToDate = userRule.IsHolidayIfMissionToDate,
                IsTransportaion = userRule.IsTransportaion,
                IsTransportaionFromDate = userRule.IsTransportaionFromDate,
                IsTransportationToDate = userRule.IsTransportationToDate
            };

            return await _mediator.Send(new CreateUserRuleCommand() { createUserRuleDto = obj });
        }
        [HttpDelete]
        public async Task<Unit> DeleteUserRule([FromBody] DeleteUserRuleDto deleteUserRuleDto) =>
            await _mediator.Send(new DeleteUserRuleCommand() { deleteUserRuleDto = deleteUserRuleDto});

        [HttpPut]
        public async Task<Unit> Update([FromBody] UpdateUserRuleDto2 userRule)
        {
            UpdateUserRuleDto obj = new()
            {
                Id = userRule.Id,
                RuleName = userRule.RuleName,
                TimeStart = userRule.TimeStart?.TimeOfDay,
                TimeEnd = userRule.TimeEnd?.TimeOfDay,
                HourDifferently = userRule.HourDifferently?.TimeOfDay,
                MinutesDifferently = userRule.MinutesDifferently?.TimeOfDay,
                MinutesLeave = userRule.MinutesLeave?.TimeOfDay,
                OverTime = userRule.OverTime,
                ThursdayOverTime = userRule.ThursdayOverTime,
                FridayOverTime = userRule.FridayOverTime,
                AttendanceonThursday = userRule.AttendanceonThursday,
                AttendanceonFriday = userRule.AttendanceonFriday,
                IsHolidayIfMission = userRule.IsHolidayIfMission,
                Time = userRule.Time?.TimeOfDay,
                IsHolidayIfMissionFromDate = userRule.IsHolidayIfMissionFromDate,
                IsHolidayIfMissionToDate = userRule.IsHolidayIfMissionToDate,
                IsTransportaion = userRule.IsTransportaion,
                IsTransportaionFromDate = userRule.IsTransportaionFromDate,
                IsTransportationToDate = userRule.IsTransportationToDate
            };
            await _mediator.Send(new UpdateUserRuleCommand() { updateUserRuleDto = obj });
            return Unit.Value;
        }
    }
}
