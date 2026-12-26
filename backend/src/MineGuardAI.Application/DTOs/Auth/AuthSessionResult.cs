using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MineGuardAI.Application.DTOs.Auth
{
    public record AuthSessionResult
    (
        AuthResponse response,
        string RefreshToken,
        DateTime RefreshExpiresAt
    );
}