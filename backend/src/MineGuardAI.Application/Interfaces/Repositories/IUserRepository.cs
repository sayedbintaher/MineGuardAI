using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Application.Common;
using MineGuardAI.Application.DTOs.Users;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string Email, CancellationToken cancellationToken = default);
        Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Role?> GetRoleByNameAsync(string roleName, CancellationToken cancellationToken = default);
        Task CreateAsync(User user, CancellationToken cancellationToken = default);
        Task<PagedResult<UserResponse>> GetPagedAsync(UserFilterRequest request, 
                                        CancellationToken cancellationToken = default);
        Task UpdateAsync(Guid id, string fullName, string email, Guid roleId, 
                         Guid actorId, CancellationToken cancellationToken = default);
        Task UpdateStatusAsync(Guid id, bool isActive, Guid actorId, 
                               CancellationToken cancellationToken = default);
    }
}