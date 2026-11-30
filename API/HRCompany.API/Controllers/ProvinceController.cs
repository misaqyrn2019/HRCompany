using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRCompany.Application.DTOs.Province;
using HRCompany.Application.Features.Province.Requests.Queries;
using HRCompany.Application.Features.Province.Requests.Commands;
using Microsoft.AspNetCore.Authorization;

namespace HRCompany.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ProvinceController : ControllerBase
    {
        IMediator _mediator;
        public ProvinceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<List<ProvinceDto>> GetAll() =>
            await _mediator.Send(new GetProvinceListRequest());

        [HttpGet("{Id}")]
        public async Task<ProvinceDto> GetDetail(int Id) =>
            await _mediator.Send(new GetProvinceDetailRequest(Id));

        [HttpPost]
        public async Task<Unit> Create([FromBody] CreateProvinceDto province) =>
            await _mediator.Send(new CreateProvinceCommand { createProvinceDto = province});

        [HttpPut]
        public async Task<UpdateProvinceDto> Update([FromBody] UpdateProvinceDto province) =>
            await _mediator.Send(new UpdateProvinceCommand { updateprovinceDto = province });
        
        [HttpDelete]
        public async Task Delete([FromBody] DeleteProvinceDto province) =>
            await _mediator.Send(new DeleteProvinceCommand { deleteProvinceDto = province });
    }
}
