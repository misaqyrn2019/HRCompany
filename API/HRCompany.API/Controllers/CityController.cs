using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRCompany.Application.DTOs.City;
using HRCompany.Application.Features.City.Requests.Queries;
using HRCompany.Application.Features.City.Requests.Commands;
using Microsoft.AspNetCore.Authorization;

namespace HRCompany.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class CityController : ControllerBase
    {
        IMediator _mediator;
        public CityController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<List<CityDto>> GetAll() =>
            await _mediator.Send(new GetCityListRequest());

        [HttpGet("{Id}")]
        public async Task<CityDto> GetDetail(int Id) =>
            await _mediator.Send(new GetCityDetailRequest(Id));

        [HttpPost]
        public async Task<Unit> Create([FromBody] CreateCityDto City) =>
            await _mediator.Send(new CreateCityCommand { createCityDto = City});

        [HttpPut]
        public async Task<UpdateCityDto> Update([FromBody] UpdateCityDto City) =>
            await _mediator.Send(new UpdateCityCommand { updateCityDto = City });
        
        [HttpDelete]
        public async Task Delete([FromBody] DeleteCityDto City) =>
            await _mediator.Send(new DeleteCityCommand { deleteCityDto = City });
    }
}
