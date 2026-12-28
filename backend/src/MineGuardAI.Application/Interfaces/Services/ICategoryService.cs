using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Application.DTOs.Categories;

namespace MineGuardAI.Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryResponse>> GetAllAsync(CategoryFilterRequest request,
                                              CancellationToken cancellationToken = default);
        Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, Guid actorId, 
                                           CancellationToken cancellationToken = default);
        Task UpdateAsync(Guid id, UpdateCategoryRequest request, Guid actorId, 
                         CancellationToken cancellationToken = default);
    }
}