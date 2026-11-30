using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRCompany.Application.DTOs.TypeLeaveRequest;
using HRCompany.Application.Features.TypeLeaveRequest.Requests.Queries;
using HRCompany.Application.Features.TypeLeaveRequest.Requests.Commands;
using Microsoft.AspNetCore.Authorization;

namespace HRCompany.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class TypeLeaveRequestController : ControllerBase
    {
        IMediator _mediator;
        public TypeLeaveRequestController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<List<TypeLeaveRequestDto>> GetAll() =>
            await _mediator.Send(new GetTypeLeaveRequestListRequest());

        [HttpGet("{Id}")]
        public async Task<TypeLeaveRequestDto> GetDetail(int Id) =>
            await _mediator.Send(new GetTypeLeaveRequestDetailRequest(Id));

        [HttpPost]
        public async Task<Unit> Create([FromBody] CreateTypeLeaveRequestDto TypeLeaveRequest) =>
            await _mediator.Send(new CreateTypeLeaveRequestCommand { createTypeLeaveRequestDto = TypeLeaveRequest });

        [HttpPut]
        public async Task<UpdateTypeLeaveRequestDto> Update([FromBody] UpdateTypeLeaveRequestDto TypeLeaveRequest) =>
            await _mediator.Send(new UpdateTypeLeaveRequestCommand { updateTypeLeaveRequestDto = TypeLeaveRequest });

        [HttpDelete]
        public async Task Delete([FromBody] DeleteTypeLeaveRequestDto TypeLeaveRequest) =>
            await _mediator.Send(new DeleteTypeLeaveRequestCommand { deleteTypeLeaveRequestDto = TypeLeaveRequest });
    }
}
