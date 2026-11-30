using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.Login;
using HRCompany.Application.Features.TokenService.Requests.Queries;
using MediatR;

namespace HRCompany.Application.Features.TokenService.Handlers.Queries
{
    public class GetRefreshTokenRequestHandler : IRequestHandler<GetRefreshTokenRequest, RefreshTokenDto>
    {
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;
        public GetRefreshTokenRequestHandler(IMapper mapper, ITokenService tokenService)
        {
            _mapper = mapper;
            _tokenService = tokenService;
        }
        public async Task<RefreshTokenDto> Handle(GetRefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var query = await _tokenService.GenerateRefreshToken(request.UserId);
            return _mapper.Map<RefreshTokenDto>(query);
        }
    }
}
