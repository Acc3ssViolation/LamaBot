using System.Globalization;
using System.Security.Claims;

namespace LamaBot.Web
{
    internal static class PrincipalExtensions
    {
        public static bool IsAuthorizedForGuild(this ClaimsPrincipal principal, ulong guildId)
        {
            return principal.HasClaim(ClaimTypes.NameIdentifier, guildId.ToString(CultureInfo.InvariantCulture));
        }
    }
}
