using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Application.Common;
using MineGuardAI.Application.DTOs.Users;

namespace MineGuardAI.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<PagedResult<UserResponse>> GetPagedAsync(
            UserFilterRequest request, CancellationToken cancellationToken = default);
        Task<UserResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<UserResponse> CreateAsync(CreateUserRequest request, 
            CancellationToken cancellationToken = default);
        Task UpdateAsync(Guid id, UpdateUserRequest request, 
            Guid actorId, CancellationToken cancellationToken);
        Task UpdateStatusAsync(Guid id, bool isActive, 
            Guid actorId, CancellationToken cancellationToken = default);
    }
}