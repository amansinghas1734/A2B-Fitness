using System.Security.Claims;

namespace A2B.Helpers
{
    /// <summary>
    /// Convenience extensions for reading authentication claims.
    /// </summary>
    public static class AuthHelper
    {
        /// <summary>Returns the logged-in user's UID, or null if not authenticated.</summary>
        public static int? GetUserId(this ClaimsPrincipal user)
        {
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : null;
        }

        /// <summary>Returns the logged-in user's username.</summary>
        public static string? GetUsername(this ClaimsPrincipal user)
            => user?.FindFirstValue(ClaimTypes.Name);

        /// <summary>Returns the logged-in user's full name (custom claim).</summary>
        public static string? GetFullName(this ClaimsPrincipal user)
            => user?.FindFirstValue("FullName");
    }
}
