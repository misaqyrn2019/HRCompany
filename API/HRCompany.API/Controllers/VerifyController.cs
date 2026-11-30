using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRCompany.Application.DTOs.Verify;
using HRCompany.Application.Features.Verify.Requests.Queries;
using HRCompany.Application.Features.Verify.Requests.Commands;
using Microsoft.AspNetCore.Authorization;

namespace HRCompany.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class VerifyController : ControllerBase
    {
        IMediator _mediator;
        public VerifyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<List<VerifyDto>> GetAll() =>
            await _mediator.Send(new GetVerifyListRequest());

        [HttpGet("{Id}")]
        public async Task<VerifyDto> GetDetail(int Id) =>
            await _mediator.Send(new GetVerifyDetailRequest(Id));

        [HttpPost]
        public async Task<Unit> Create([FromBody] CreateVerifyDto Verify) =>
            await _mediator.Send(new CreateVerifyCommand { createVerifyDto = Verify});

        [HttpPut]
        public async Task<UpdateVerifyDto> Update([FromBody] UpdateVerifyDto Verify) =>
            await _mediator.Send(new UpdateVerifyCommand { updateVerifyDto = Verify });
        
        [HttpDelete]
        public async Task Delete([FromBody] DeleteVerifyDto Verify) =>
            await _mediator.Send(new DeleteVerifyCommand { deleteVerifyDto = Verify });
    }
}
