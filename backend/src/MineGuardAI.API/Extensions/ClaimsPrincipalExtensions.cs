using System.Security.Claims;

namespace MineGuardAI.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal principal)
        {
            var subject = principal.FindFirst("sub")?.Value;
            if (!Guid.TryParse(subject, out var userId))
            {
                throw new InvalidOperationException("Authenticated user identifier is missing.");
            }
            return userId;
        }
    }
}