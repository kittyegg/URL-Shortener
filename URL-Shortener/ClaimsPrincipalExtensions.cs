using System.Security.Claims;

namespace URL_Shortener
{
    public static class ClaimsPrincipalExtensions
    {
        public static bool IsAdminOrOwner(this ClaimsPrincipal user, long ownerId)
        {
            var role = user.FindFirstValue(ClaimTypes.Role);
            var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return role == Enums.UserRoles.Admin || (id != null && long.TryParse(id, out long userId) && userId == ownerId);
        }
    }
}
