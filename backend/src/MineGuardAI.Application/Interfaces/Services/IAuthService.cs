using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Application.DTOs.Auth;

namespace MineGuardAI.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthSessionResult?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
        Task<AuthSessionResult?> RefreshAsync(string? refreshToken, CancellationToken cancellationToken = default);
        Task LogoutAsync(string? refreshToken, CancellationToken cancellationToken = default);
        Task<AuthUserResponse?> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}