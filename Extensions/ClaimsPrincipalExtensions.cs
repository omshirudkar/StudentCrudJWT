// Extensions/ClaimsPrincipalExtensions.cs

using System.Security.Claims;
using System;

namespace StudentCrudJWT.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new InvalidOperationException("User ID claim (ClaimTypes.NameIdentifier) is missing from the token. Check your AuthController token generation.");
            }

            if (int.TryParse(userIdClaim, out var userId))
            {
                return userId;
            }

            throw new InvalidOperationException($"User ID claim value '{userIdClaim}' could not be parsed as an integer. Token is malformed.");
        }
    }
}