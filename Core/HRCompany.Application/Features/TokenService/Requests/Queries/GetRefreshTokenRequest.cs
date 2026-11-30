using HRCompany.Application.DTOs.Login;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.TokenService.Requests.Queries
{
    public class GetRefreshTokenRequest : IRequest<RefreshTokenDto>
    {
        public int UserId { get; set; }
    }
}
