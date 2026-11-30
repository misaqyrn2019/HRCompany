using HRCompany.Application.Contracts.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using HRCompany.Domain.Models;
using HRCompany.Application.DTOs.Login;
using Microsoft.EntityFrameworkCore;

namespace HRCompany.Persistence.Repositories
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly HRCompanyDbContext _context;

        public TokenService(IConfiguration config, HRCompanyDbContext context)
        {
            _config = config;
            _context = context;
        }

        public async Task<string> GenerateAccessToken(Personnel user)
        {
            if (user == null)
                throw new UnauthorizedAccessException("کاربر پیدا نشد.");

            var jwtSettings = _config.GetSection("Jwt");
            var keyString = jwtSettings["Key"] ?? throw new Exception("JWT Key is missing");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, $"{user.Name} {user.Family}"),
                new Claim("UserName", user.UserName ?? ""),
                new Claim("CodePersonnel", user.CodePersonnel?.ToString() ?? "")
            };

            if (user.IsAdmin)
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: creds);

            return await Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
        }

        public async Task<RefreshToken> GenerateRefreshToken(int userId)
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);

            var refreshToken = new RefreshToken
            {
                Token = Convert.ToBase64String(randomNumber),
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                UserId = userId
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return refreshToken;
        }

        public async Task<AuthResponseDto> RefreshToken(string refreshToken)
        {
            var tokenInDb = await _context.RefreshTokens
                .FirstOrDefaultAsync(x => x.Token == refreshToken);

            if (tokenInDb == null || tokenInDb.IsRevoked || tokenInDb.ExpiryDate < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Invalid refresh token");

            var user = await _context.Personnel.Include(x => x.IdUserRuleNavigation)
                .SingleOrDefaultAsync(x => x.Id == tokenInDb.UserId);
            if (user == null || user.Enable != true)
                throw new UnauthorizedAccessException("کاربر فعال نیست.");

            var newAccessToken = await GenerateAccessToken(user);

            // (اختیاری ولی حرفه‌ای)
            tokenInDb.IsRevoked = true;

            var newRefreshToken = await GenerateRefreshToken(user.Id);

            return new AuthResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken.Token
            };
        }
    }
}
