using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using MineGuardAI.Application.DTOs.Auth;
using MineGuardAI.Application.Interfaces.Services;
using MineGuardAI.Domain.Entities;
using MineGuardAI.Infrastructure.Configurations;

namespace MineGuardAI.Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtOptions _options;
        public TokenService(JwtOptions options)
        {
            _options = options;
        }
        public string GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(32);

            return Convert.ToHexString(randomBytes);
        }

        public AccessTokenResult GenerateAccessToken(User user, Guid familyId, DateTime sessionExpiresAt)
        {
            var now = DateTime.UtcNow;

            var accessTokenExpiry = now.AddMinutes(JwtOptions.AccessTokenMinutes);

            var expiresAt = accessTokenExpiry < sessionExpiresAt 
                ? accessTokenExpiry 
                : sessionExpiresAt;
            
            if (expiresAt <= now)
            {
                throw new InvalidOperationException("Cannot issue a token for an expired session");
            }
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Iat, 
                    EpochTime.GetIntDate(now).ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64),
                new("name", user.FullName),
                new("role", user.Role.Name),
                new("sid", familyId.ToString())
            };

            var signingKey = new SymmetricSecurityKey(Convert.FromBase64String(_options.Secret));

            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: credentials
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);

            return new AccessTokenResult(accessToken, expiresAt);
        }

        public string HashRefreshToken(string refreshToken)
        {
            var bytes = Encoding.UTF8.GetBytes(refreshToken);

            var hash = SHA256.HashData(bytes);

            return Convert.ToHexString(hash);
        }
    }
}