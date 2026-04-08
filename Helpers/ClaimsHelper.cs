using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace InventoryAPI.Helpers;

public static class ClaimsHelper
{
    /// <summary>Extrae el UserId del sub claim del JWT.</summary>
    public static int GetUserId(ClaimsPrincipal principal)
    {
        var sub = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
               ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(sub, out var id)
            ? id
            : throw new UnauthorizedAccessException("Token inválido: UserId no encontrado.");
    }
}
