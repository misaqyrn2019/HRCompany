using HRCompany.Application.DTOs.Login;
using HRCompany.Application.DTOs.Personnel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.TokenService.Requests.Queries
{
    public class GetAccessTokenRequest : IRequest<AuthResponseDto>
    {
        public LoginPersonnelDto personnelDto { get; set; }
    }
}
