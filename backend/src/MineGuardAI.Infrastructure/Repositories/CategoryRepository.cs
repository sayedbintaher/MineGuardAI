using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MineGuardAI.Application.DTOs.Categories;
using MineGuardAI.Application.Exceptions;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Domain.Entities;
using MineGuardAI.Infrastructure.Database;
using Npgsql;

namespace MineGuardAI.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly MineGuardDbContext _dbContext;
        public CategoryRepository(MineGuardDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task CreateAsync(EquipmentCategory category, CancellationToken cancellationToken = default)
        {
            _dbContext.EquipmentCategories.Add(category);
            await SaveCategoryChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<EquipmentCategory>> GetAllAsync(CategoryFilterRequest request, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.EquipmentCategories.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLowerInvariant();
                query = query.Where(x => x.Name.ToLower().Contains(search) ||
                        (x.Description != null && x.Description.ToLower().Contains(search)));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == request.IsActive.Value);
            }

            return await query.OrderBy(x => x.Name).ThenBy(x => x.Id).ToListAsync(cancellationToken);
        }

        public async Task<EquipmentCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.EquipmentCategories.AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task UpdateAsync(Guid id, string name, string? description, bool isActive, Guid actorId, CancellationToken cancellationToken = default)
        {
            var category = await _dbContext.EquipmentCategories
                                  .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (category is null)
            {
                throw new NotFoundException("Equipment category was not found.");
            }

            category.Name = name;
            category.Description = description;
            category.IsActive = isActive;
            category.UpdatedAt = DateTime.UtcNow;
            category.UpdatedBy = actorId;

            await SaveCategoryChangesAsync(cancellationToken);
        }
        private async Task SaveCategoryChangesAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (exception.InnerException is
                PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "IX_equipment_categories_name"
                or "ux_equipment_categories_name_ci"
            })
            {
                throw new ConflictException("An equipment category with this name " +
                "already exists.");
            }
        }
    }
}