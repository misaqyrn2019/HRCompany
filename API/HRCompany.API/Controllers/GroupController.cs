using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRCompany.Application.DTOs.Group;
using HRCompany.Application.Features.Group.Requests.Queries;
using HRCompany.Application.Features.Group.Requests.Commands;
using Microsoft.AspNetCore.Authorization;

namespace HRCompany.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class GroupController : ControllerBase
    {
        IMediator _mediator;
        public GroupController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<List<GroupDto>> GetAll() =>
            await _mediator.Send(new GetGroupListRequest());

        [HttpGet("{Id}")]
        public async Task<GroupDto> GetDetail(int Id) =>
            await _mediator.Send(new GetGroupDetailRequest(Id));

        [HttpPost]
        public async Task<Unit> Create([FromBody] CreateGroupDto Group) =>
            await _mediator.Send(new CreateGroupCommand { createGroupDto = Group });

        [HttpPut]
        public async Task<UpdateGroupDto> Update([FromBody] UpdateGroupDto Group) =>
            await _mediator.Send(new UpdateGroupCommand { updateGroupDto = Group });

        [HttpDelete]
        public async Task Delete([FromBody] DeleteGroupDto Group) =>
            await _mediator.Send(new DeleteGroupCommand { deleteGroupDto = Group });
    }
}
