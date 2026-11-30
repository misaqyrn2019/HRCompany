using HRCompany.Application.DTOs.City;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.City.Requests.Commands
{
    public class UpdateCityCommand : IRequest<UpdateCityDto>
    {
        public UpdateCityDto updateCityDto { get; set; }
    }
}
