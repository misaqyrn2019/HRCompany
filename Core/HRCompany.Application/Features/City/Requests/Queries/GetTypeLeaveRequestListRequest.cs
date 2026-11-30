using HRCompany.Application.DTOs.City;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.City.Requests.Queries
{
    public class GetCityListRequest : IRequest<List<CityDto>>
    {
    }
}
