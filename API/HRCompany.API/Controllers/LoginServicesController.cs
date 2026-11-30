using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRCompany.Application.DTOs.Login;
using HRCompany.Application.DTOs.Personnel;
using HRCompany.Application.Features.TokenService.Requests.Queries;

namespace HRCompany.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginServicesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public LoginServicesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("AccessToken")]
        public async Task<AuthResponseDto> AccessToken([FromBody] LoginPersonnelDto personnelDto) =>
            await _mediator.Send(new GetAccessTokenRequest() { personnelDto = personnelDto});

        [HttpPost("RefreshToken")]
        public async Task<AuthResponseDto> RefreshToken([FromBody] string refreshToken)
        {
            return await _mediator.Send(new GetRefreshToken2Request { Token = refreshToken });
        }
    }
}
