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
    public class GetRefreshToken2RequestHandler : IRequestHandler<GetRefreshToken2Request, AuthResponseDto>
    {
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;
        public GetRefreshToken2RequestHandler(IMapper mapper, ITokenService tokenService)
        {
            _mapper = mapper;
            _tokenService = tokenService;
        }
        public async Task<AuthResponseDto> Handle(GetRefreshToken2Request request, CancellationToken cancellationToken)
        {
            var query = await _tokenService.RefreshToken(request.Token);
            return _mapper.Map<AuthResponseDto>(query);
        }
    }
}
