using HRCompany.Application.DTOs.Calendar;
using HRCompany.Application.Features.Calendar.Requests.Commands;
using HRCompany.Application.Features.Calendar.Requests.Queries;
using HRCompany.Application.Features.City.Requests.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HRCompany.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class CalendarController : ControllerBase
    {
        IMediator _mediator;
        public CalendarController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<List<CalendarDto>> GetAll() =>
            await _mediator.Send(new GetCalendarListRequest());

        [HttpGet("/GetDetail/{Id}")]
        [HttpGet("GetDetail/{Id}")]
        public async Task<CalendarDto> GetDetail(int Id) =>
            await _mediator.Send(new GetCalendarDetailRequest(Id));

        [HttpGet("GetWithDateFilter/{FromDate}/{ToDate}")]
        public async Task<List<CalendarDto>> GetWithDateFilter(DateTime FromDate,DateTime ToDate) =>
            await _mediator.Send(new GetCalendarWithDateFilterRequest(FromDate, ToDate));

        [HttpPost]
        public async Task<Unit> Create([FromBody] CreateCalendarDto Calendar) =>
            await _mediator.Send(new CreateCalendarCommand { createCalendarDto = Calendar });

        [HttpPut]
        public async Task<UpdateCalendarDto> Update([FromBody] UpdateCalendarDto Calendar) =>
            await _mediator.Send(new UpdateCalendarCommand { updateCalendarDto = Calendar });

        [HttpDelete]
        public async Task Delete([FromBody] DeleteCalendarDto Calendar) =>
            await _mediator.Send(new DeleteCalendarCommand { deleteCalendarDto = Calendar });
    }
}
