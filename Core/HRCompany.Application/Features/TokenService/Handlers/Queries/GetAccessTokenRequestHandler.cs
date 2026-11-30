using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.Login;
using HRCompany.Application.Features.TokenService.Requests.Queries;
using HRCompany.Domain.Models;
using MediatR;
using HRCompany.Application.Security;

namespace HRCompany.Application.Features.TokenService.Handlers.Queries
{
    public class GetAccessTokenRequestHandler : IRequestHandler<GetAccessTokenRequest, AuthResponseDto>
    {
        private readonly ITokenService _tokenService;
        private readonly IPersonnelRepository _personnelRepository;
        private readonly IMapper _mapper;
        public GetAccessTokenRequestHandler(ITokenService tokenService, IMapper mapper, IPersonnelRepository personnelRepository)
        {
            _tokenService = tokenService;
            _mapper = mapper;
            _personnelRepository = personnelRepository;
        }
        public async Task<AuthResponseDto> Handle(GetAccessTokenRequest request, CancellationToken cancellationToken)
        {
            var user = await _personnelRepository.GetDetail(request.personnelDto.UserName);
            if (user == null || user.Enable != true || !PersonnelPasswords.Matches(user, request.personnelDto.Password))
                throw new UnauthorizedAccessException("نام کاربری یا رمز عبور نادرست است.");

            var accessToken = await _tokenService.GenerateAccessToken(user);
            var refreshToken = await _tokenService.GenerateRefreshToken(user.Id);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token
            };
        }
    }
}
