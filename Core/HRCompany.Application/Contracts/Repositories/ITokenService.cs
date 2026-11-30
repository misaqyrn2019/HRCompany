using HRCompany.Application.DTOs.Login;
using HRCompany.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Contracts.Repositories
{
    public interface ITokenService
    {
        Task<string> GenerateAccessToken(Personnel user);
        Task<RefreshToken> GenerateRefreshToken(int userId);
        Task<AuthResponseDto> RefreshToken(string refreshToken);
    }
}
