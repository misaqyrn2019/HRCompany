using HRCompany.Application.DTOs.City;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.City.Requests.Commands
{
    public class CreateCityCommand : IRequest<Unit>
    {
        public CreateCityDto createCityDto { get; set; }
    }
}
