using HRCompany.Application.DTOs.Province;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Province.Requests.Queries
{
    public class GetProvinceDetailRequest : IRequest<ProvinceDto>
    {
        public GetProvinceDetailRequest(int Id)
        {
            this.Id = Id;
        }
        public int Id { get; set; }
    }
}
