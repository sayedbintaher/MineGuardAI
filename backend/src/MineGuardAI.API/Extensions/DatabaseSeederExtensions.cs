using System.Net.Mail;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Application.Interfaces.Services;
using MineGuardAI.Domain.Common;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.API.Extensions;

public static class DatabaseSeederExtensions
{
    public static async Task SeedAdminAsync(
        this WebApplication app,
        CancellationToken cancellationToken = default)
    {
        var enabled = app.Configuration
            .GetValue<bool>("SeedAdmin:Enabled");

        if (!enabled)
        {
            return;
        }

        var email = app.Configuration["SeedAdmin:Email"]?
            .Trim()
            .ToLowerInvariant();

        var fullName =
            app.Configuration["SeedAdmin:FullName"]?
                .Trim();

        var password =
            app.Configuration["SeedAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email)
            || email.Length > 254
            || !MailAddress.TryCreate(
                email,
                out var parsedEmail)
            || parsedEmail.Address != email)
        {
            throw new InvalidOperationException(
                "A valid seed administrator email is required.");
        }

        await using var scope =
            app.Services.CreateAsyncScope();

        var userRepository = scope.ServiceProvider
            .GetRequiredService<IUserRepository>();

        var passwordService = scope.ServiceProvider
            .GetRequiredService<IPasswordService>();

        var existingUser = await userRepository
            .GetByEmailAsync(
                email,
                cancellationToken);

        if (existingUser is not null)
        {
            if (existingUser.Role.Name != RoleNames.Admin)
            {
                throw new InvalidOperationException(
                    "The seed email belongs to a non-admin account.");
            }

            app.Logger.LogInformation(
                "Seed administrator already exists.");

            return;
        }

        if (string.IsNullOrWhiteSpace(fullName)
            || fullName.Length > 150
            || string.IsNullOrWhiteSpace(password)
            || password.Length < 15
            || password.Length > 128)
        {
            throw new InvalidOperationException(
                "Valid administrator details and a password " +
                "between 15 and 128 characters are required.");
        }

        var adminRole = await userRepository
            .GetRoleByNameAsync(
                RoleNames.Admin,
                cancellationToken);

        if (adminRole is null)
        {
            throw new InvalidOperationException(
                "The Admin role does not exist. " +
                "Apply the database migrations first.");
        }

        var admin = new User
        {
            FullName = fullName,

            Email = email,

            RoleId = adminRole.Id,

            IsActive = true,

            CreatedAt = DateTime.UtcNow
        };

        admin.PasswordHash = passwordService.HashPassword(
            admin,
            password);

        await userRepository.CreateAsync(
            admin,
            cancellationToken);

        app.Logger.LogInformation(
            "Initial administrator account created.");
    }
}
