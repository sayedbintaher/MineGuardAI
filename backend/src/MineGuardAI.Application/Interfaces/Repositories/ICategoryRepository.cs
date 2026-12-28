using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Application.DTOs.Categories;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Application.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<IReadOnlyList<EquipmentCategory>> GetAllAsync(CategoryFilterRequest request, 
                                               CancellationToken cancellationToken = default);  
        Task<EquipmentCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task CreateAsync(EquipmentCategory category, CancellationToken cancellationToken = default);
        Task UpdateAsync(Guid id, string name, string? description, bool isActive,
                        Guid actorId, CancellationToken cancellationToken = default);
    }
}