using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Application.DTOs.Auth;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Application.Interfaces.Services
{
    public interface ITokenService
    {
        AccessTokenResult GenerateAccessToken(User user, Guid familyId, DateTime sessionExpiresAt);
        string GenerateRefreshToken();
        string HashRefreshToken(string refreshToken);
    }
}