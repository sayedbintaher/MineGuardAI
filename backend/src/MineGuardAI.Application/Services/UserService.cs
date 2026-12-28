using MineGuardAI.Application.Common;
using MineGuardAI.Application.DTOs.Users;
using MineGuardAI.Application.Exceptions;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Application.Interfaces.Services;
using MineGuardAI.Domain.Common;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    private readonly IPasswordService _passwordService;

    public UserService(
        IUserRepository userRepository,
        IPasswordService passwordService)
    {
        _userRepository = userRepository;

        _passwordService = passwordService;
    }

    public async Task<PagedResult<UserResponse>>
        GetPagedAsync(
            UserFilterRequest request,
            CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetPagedAsync(
            request,
            cancellationToken);
    }

    public async Task<UserResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (user is null)
        {
            throw new NotFoundException(
                "User was not found.");
        }

        return MapUser(user, user.Role.Name);
    }

    public async Task<UserResponse> CreateAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = request.Email
            .Trim()
            .ToLowerInvariant();

        var existingUser = await _userRepository
            .GetByEmailAsync(
                email,
                cancellationToken);

        if (existingUser is not null)
        {
            throw new ConflictException(
                "A user with this email already exists.");
        }

        var role = await _userRepository
            .GetRoleByNameAsync(
                request.Role,
                cancellationToken);

        if (role is null)
        {
            throw new NotFoundException(
                "The specified role was not found.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),

            Email = email,

            RoleId = role.Id,

            IsActive = true,

            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash =
            _passwordService.HashPassword(
                user,
                request.Password);

        await _userRepository.CreateAsync(
            user,
            cancellationToken);

        return MapUser(user, role.Name);
    }

    public async Task UpdateAsync(
        Guid id,
        UpdateUserRequest request,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        if (id == actorId
            && request.Role != RoleNames.Admin)
        {
            throw new ConflictException(
                "You cannot change your own administrator role.");
        }

        var role = await _userRepository
            .GetRoleByNameAsync(
                request.Role,
                cancellationToken);

        if (role is null)
        {
            throw new NotFoundException(
                "The specified role was not found.");
        }

        await _userRepository.UpdateAsync(
            id,
            request.FullName.Trim(),
            request.Email.Trim().ToLowerInvariant(),
            role.Id,
            actorId,
            cancellationToken);
    }

    public async Task UpdateStatusAsync(
        Guid id,
        bool isActive,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        if (id == actorId && !isActive)
        {
            throw new ConflictException(
                "You cannot deactivate your own account.");
        }

        await _userRepository.UpdateStatusAsync(
            id,
            isActive,
            actorId,
            cancellationToken);
    }

    private static UserResponse MapUser(
        User user,
        string roleName)
    {
        return new UserResponse
        {
            Id = user.Id,

            FullName = user.FullName,

            Email = user.Email,

            Role = roleName,

            IsActive = user.IsActive,

            CreatedAt = user.CreatedAt,

            UpdatedAt = user.UpdatedAt
        };
    }
}
