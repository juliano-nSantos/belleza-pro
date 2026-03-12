using System.Security.Claims;

namespace BellezaPro.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            if (principal is null)
                throw new ArgumentNullException(nameof(principal));

            var claim = principal.FindFirst(ClaimTypes.NameIdentifier);

            return claim?.Value == null ? 0 : Convert.ToInt32(claim?.Value);
        }

        public static string GetUserEmail(this ClaimsPrincipal principal)
        {
            if (principal is null)
                throw new ArgumentNullException(nameof(principal));

            var claim = principal.FindFirst(ClaimTypes.Email);

            return claim?.Value ?? string.Empty;
        }

        public static string GetNomeCurto(this ClaimsPrincipal principal)
        {
            if (principal is null)
                throw new ArgumentNullException(nameof(principal));

            var claim = principal.FindFirst("nome_curto");

            return claim?.Value ?? string.Empty;
        }

        public static string GetUserName(this ClaimsPrincipal principal)
        {
            if (principal is null)
                throw new ArgumentNullException(nameof(principal));

            var claim = principal.FindFirst("user_name");

            return claim?.Value ?? string.Empty;
        }

        public static string GetUserRole(this ClaimsPrincipal principal)
        {
            if (principal is null)
                throw new ArgumentNullException(nameof(principal));

            var claim = principal.FindFirst(ClaimTypes.Role);

            return claim?.Value ?? string.Empty;
        }
    }
}
