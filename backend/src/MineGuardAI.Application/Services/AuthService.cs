using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Application.DTOs.Auth;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Application.Interfaces.Services;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IPasswordService _passwordService;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, IRefreshTokenRepository refreshTokenRepository,
                          IPasswordService passwordService, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _passwordService = passwordService;
            _tokenService = tokenService;
        }

        public async Task<AuthUserResponse?> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if( user is null || !user.IsActive)
            {
                return null;
            }

            return MapUser(user);
        }

        public async Task<AuthSessionResult?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

            var passwordIsValid = _passwordService.VerifyPassword(user, request.Password);

            if(user is null || !passwordIsValid || !user.IsActive)
            {
                return null;
            }

            var rawRefreshToken = _tokenService.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                FamilyId = Guid.NewGuid(),
                TokenHash = _tokenService.HashRefreshToken(rawRefreshToken)
            };

            var savedToken = await _refreshTokenRepository.CreateAsync(refreshToken,
                                user.PasswordHash, cancellationToken);
            
            if (savedToken is null)
            {
                return null;
            }

            return CreateSessionResult(user, savedToken, rawRefreshToken);
        }

        public async Task LogoutAsync(string? refreshToken, CancellationToken cancellationToken = default)
        {
            if(!IsRefreshTokenFormatValid(refreshToken))
            {
                return;
            }

            var tokenHash = _tokenService.HashRefreshToken(refreshToken!); 

            await _refreshTokenRepository.RevokeSessionAsync(tokenHash, cancellationToken);  
        }
        public async Task<AuthSessionResult?> RefreshAsync(string? refreshToken, CancellationToken cancellationToken = default)
        {
            if(!IsRefreshTokenFormatValid(refreshToken))
            {
                return null;
            }
            var currentTokenHash = _tokenService.HashRefreshToken(refreshToken!);

            var newRefreshToken = _tokenService.GenerateRefreshToken();
            var newTokenHash = _tokenService.HashRefreshToken(newRefreshToken);
            var rotatedToken = await _refreshTokenRepository.RotateAsync(currentTokenHash,
                                     Guid.NewGuid(), newTokenHash, cancellationToken);
            
            if(rotatedToken is null)
            {
                return null;
            }

            var user = await _userRepository.GetByIdAsync(rotatedToken.UserId, cancellationToken);

            if(user is null || !user.IsActive || rotatedToken.ExpiresAt <= DateTime.UtcNow)
            {
                await _refreshTokenRepository.RevokeSessionAsync(newTokenHash, cancellationToken);
                return null;
            }
            return CreateSessionResult(user, rotatedToken, newRefreshToken);
        }

        public AuthSessionResult CreateSessionResult(User user, RefreshToken refreshToken, 
                                                    string rawRefreshToken)
        {
            var accessToken = _tokenService.GenerateAccessToken(user, refreshToken.FamilyId,
                                            refreshToken.ExpiresAt);
            var response = new AuthResponse(accessToken.Token, accessToken.ExpiresAt,
                                            MapUser(user));
            return new AuthSessionResult(response, rawRefreshToken, refreshToken.ExpiresAt);
        }

        private static AuthUserResponse MapUser(User user)
        {
            return new AuthUserResponse
            (
                user.Id, 
                user.FullName,
                user.Email,
                user.Role.Name
            );
        }

        private static bool IsRefreshTokenFormatValid(string? token)
        {
            return token is { Length: 64 } && token.All(Uri.IsHexDigit); 
        }
    }
}