using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MineGuardAI.Application.Interfaces.Services;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Infrastructure.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly User _dummyUser = new();
        private readonly string _dummyHash;
        public PasswordService()
        {
            var options = Options.Create(
                new PasswordHasherOptions
                {
                    CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV3
                }
            );
            _passwordHasher = new PasswordHasher<User>(options);
            _dummyHash = _passwordHasher.HashPassword(_dummyUser, Convert.ToHexString(
                RandomNumberGenerator.GetBytes(32)
            ));
        }
        public string HashPassword(User user, string password)
        {
            return _passwordHasher.HashPassword(user, password);
        }

        public bool VerifyPassword(User? user, string password)
        {
            var result = _passwordHasher.VerifyHashedPassword(user ?? _dummyUser, 
            user?.PasswordHash ?? _dummyHash, password);

            return user is not null && result != PasswordVerificationResult.Failed;
        }
    }
}