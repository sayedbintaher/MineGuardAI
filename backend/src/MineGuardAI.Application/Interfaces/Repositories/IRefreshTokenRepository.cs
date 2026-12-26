using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Application.Interfaces.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> CreateAsync(RefreshToken token, string expectedPasswordHash, CancellationToken cancellationToken = default);
        Task<RefreshToken?> RotateAsync(string currentTokenHash, Guid newTokenId, 
                    string newTokenHash, CancellationToken cancellationToken = default);
        Task RevokeSessionAsync(string tokenHash, CancellationToken cancellationToken = default);
        Task<bool> IsSessionActiveAsync(Guid userId, Guid familyId, string roleName, CancellationToken cancellationToken = default);
    }
}