using HRCompany.Application.DTOs.PeriodeDate;
using HRCompany.Application.Features.PeriodeDate.Requests.Commands;
using HRCompany.Application.Features.PeriodeDate.Requests.Queries;
using HRCompany.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HRCompany.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class PeriodeDateController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PeriodeDateController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("Api/GetAll")]
        public async Task<List<PeriodeDateDto>> GetAll() =>
            await _mediator.Send(new PeriodeDateListRequest());

        [HttpGet("Api/GetPeriodeDateGetLast")]
        public async Task<PeriodeDateDto> GetPeriodeDateGetLast() =>
            await _mediator.Send(new PeriodeDateGetLastRequest());

        [HttpGet("Api/GetPeriodeDateDetail/{Id}")]
        public async Task<PeriodeDateDto> GetPeriodeDateDetail(int Id) =>
            await _mediator.Send(new PeriodeDateDetailRequest() { Id = Id });

        [HttpPost]
        public async Task<CreatePeriodeDateDto> Add([FromBody] CreatePeriodeDateDto periodeDate)
        {
            await _mediator.Send(new CreatePeriodeDateRequest { periodeDate = periodeDate });
            return periodeDate;
        }

        [HttpDelete]
        public async Task DeletePeriodeDate(int Id) =>
            await _mediator.Send(new DeletePeriodeDateRequest() { Id = Id });

        [HttpPut]
        public async Task UpdatePeriodeDate(UpdatePeriodeDateDto updatePeriodeDateDto) =>
            await _mediator.Send(new UpdatePeriodeDateRequest() { updatePeriodeDto = updatePeriodeDateDto });
    }
}
