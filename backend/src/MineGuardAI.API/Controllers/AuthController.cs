using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MineGuardAI.Application.DTOs.Auth;
using MineGuardAI.Application.Interfaces.Services;

namespace MineGuardAI.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AuthController : ControllerBase
    {
        private const string RefreshCookieName = "__Host-mineguard-refresh";
        private const string CsrfHeaderName = "X-MineGuard-CSRF";
        private readonly IAuthService _authService;
        private readonly string _allowedOrigin;
        public AuthController(IAuthService authService, IConfiguration configuration)
        {
            _authService = authService;
            _allowedOrigin = new Uri(configuration["Auth:AllowedOrigin"]!)
                                 .GetLeftPart(UriPartial.Authority);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-login")]
        public async Task<IActionResult> Login(
    [FromBody] LoginRequest request,
    [FromHeader(Name = CsrfHeaderName)] string? csrf,
    CancellationToken cancellationToken)
        {
            if (!IsTrustedRequest(csrf))
            {
                return Problem(
                    statusCode: StatusCodes.Status403Forbidden,
                    title: "Untrusted authentication request."
                );
            }

            var result = await _authService.LoginAsync(
                request,
                cancellationToken);

            if (result is null)
            {
                return Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Invalid email or password."
                );
            }

            SetRefreshCookie(
                result.RefreshToken,
                result.RefreshExpiresAt);

            return Ok(result.response);
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-session")]
        public async Task<IActionResult> Logout([FromHeader(Name = CsrfHeaderName)] string? csrf,
                     CancellationToken cancellationToken)
        {
            if (!IsTrustedRequest(csrf))
            {
                return Problem(
                    statusCode: StatusCodes.Status403Forbidden,
                    title: "Untrusted authentication request"
                );
            }
            var refreshToken = Request.Cookies[RefreshCookieName];

            await _authService.LogoutAsync(refreshToken, cancellationToken);

            DeleteRefreshCookie();
            return NoContent();
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me(CancellationToken cancellationToken)
        {
            var subject = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (!Guid.TryParse(subject, out var userId))
            {
                return Unauthorized();
            }

            var response = await _authService.GetCurrentUserAsync(userId, cancellationToken);

            if (response is null)
            {
                return Unauthorized();
            }
            return Ok(response);
        }
        [HttpPost("refresh")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-session")]
        public async Task<IActionResult> Refresh(
    [FromHeader(Name = CsrfHeaderName)] string? csrf,
    CancellationToken cancellationToken)
        {
            if (!IsTrustedRequest(csrf))
            {
                return Problem(
                    statusCode: StatusCodes.Status403Forbidden,
                    title: "Untrusted authentication request."
                );
            }

            var refreshToken = Request.Cookies[RefreshCookieName];

            var result = await _authService.RefreshAsync(
                refreshToken,
                cancellationToken);

            if (result is null)
            {
                DeleteRefreshCookie();

                return Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Invalid or expired session."
                );
            }

            SetRefreshCookie(
                result.RefreshToken,
                result.RefreshExpiresAt);

            return Ok(result.response);
        }
        private void SetRefreshCookie(string refreshToken, DateTime expiresAt)
        {
            var options = CreateCookieOptions();

            options.Expires = new DateTimeOffset(expiresAt);

            Response.Cookies.Append(RefreshCookieName, refreshToken, options);
        }
        private void DeleteRefreshCookie()
        {
            Response.Cookies.Delete(RefreshCookieName, CreateCookieOptions());
        }

        private static CookieOptions CreateCookieOptions()
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                IsEssential = true
            };
        }

        private bool IsTrustedRequest(string? csrf)
        {
            if (!Request.IsHttps || csrf != "1")
            {
                return false;
            }

            var origin = Request.Headers["Origin"].ToString();

            if (!string.IsNullOrEmpty(origin))
            {
                return string.Equals(origin, _allowedOrigin, StringComparison.OrdinalIgnoreCase);
            }

            var referer = Request.Headers["Referer"].ToString();

            return Uri.TryCreate(referer, UriKind.Absolute, out var refererUri)
                && string.Equals(refererUri.GetLeftPart(UriPartial.Authority), _allowedOrigin,
                StringComparison.OrdinalIgnoreCase);
        }
    }
}