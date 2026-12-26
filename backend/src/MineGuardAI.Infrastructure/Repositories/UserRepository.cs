using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Domain.Entities;
using MineGuardAI.Infrastructure.Database;

namespace MineGuardAI.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MineGuardDbContext _context;
        public UserRepository(MineGuardDbContext context)
        {
            _context = context;
        }
        public async Task CreateAsync(User user, CancellationToken cancellationToken = default)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<User?> GetByEmailAsync(string Email, CancellationToken cancellationToken = default)
        {
            return await _context.Users.AsNoTracking()
                                 .Include(x => x.Role)
                                 .FirstOrDefaultAsync(x => x.Email == Email,
                                  cancellationToken);
        }

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Users.AsNoTracking()
                                 .Include(x => x.Role)
                                 .FirstOrDefaultAsync(x => x.Id == id,
                                  cancellationToken);
        }

        public async Task<Role?> GetRoleByNameAsync(string roleName, CancellationToken cancellationToken = default)
        {
            return await _context.Roles.AsNoTracking()
                                 .FirstOrDefaultAsync(x => x.Name == roleName,
                                  cancellationToken);
        }
    }
}