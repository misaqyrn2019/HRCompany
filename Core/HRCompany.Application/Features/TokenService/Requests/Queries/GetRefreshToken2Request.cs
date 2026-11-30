using HRCompany.Application.DTOs.Login;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.TokenService.Requests.Queries
{
    public class GetRefreshToken2Request : IRequest<AuthResponseDto>
    {
        public string Token { get; set; }
    }
}
