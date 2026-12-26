using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MineGuardAI.Application.DTOs.Auth
{
    public record AuthResponse
    (
        string AccessToken,
        DateTime ExpiresAt,
        AuthUserResponse User
    );
    
}