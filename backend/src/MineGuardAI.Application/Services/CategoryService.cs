using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Application.DTOs.Categories;
using MineGuardAI.Application.Exceptions;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Application.Interfaces.Services;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, Guid actorId, CancellationToken cancellationToken = default)
        {
            var category = new EquipmentCategory
            {
                Name = request.Name.Trim(),
                Description = NormalizeDescription(request.Description),
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorId
            };

            await _categoryRepository.CreateAsync(category, cancellationToken);
            return MapCategory(category);
        }

        public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(CategoryFilterRequest request, CancellationToken cancellationToken = default)
        {
            var categories = await _categoryRepository.GetAllAsync(request, cancellationToken);
            return categories.Select(MapCategory).ToList();
        }

        public async Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);

            if(category is null)
            {
                throw new NotFoundException("Equipment category was not found.");
            }
            return MapCategory(category);
        }

        public async Task UpdateAsync(Guid id, UpdateCategoryRequest request, Guid actorId, CancellationToken cancellationToken = default)
        {
            await _categoryRepository.UpdateAsync(
                        id, 
                        request.Name.Trim(),
                        NormalizeDescription(request.Description),
                        request.IsActive!.Value,
                        actorId, 
                        cancellationToken
            );
        }

        private static string? NormalizeDescription(string? description)
        {
            return string.IsNullOrWhiteSpace(description) ? null :
                description.Trim();
        }

        private static CategoryResponse MapCategory(EquipmentCategory category)
        {
            return new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                CreatedBy = category.CreatedBy,
                UpdatedBy = category.UpdatedBy,
                UpdatedAt = category.UpdatedAt
            };
        }
    }
}