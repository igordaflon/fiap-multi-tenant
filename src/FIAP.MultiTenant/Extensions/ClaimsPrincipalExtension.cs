using System.Security.Claims;

namespace FIAP.MultiTenant.API.Extensions;

public static class ClaimsPrincipalExtension
{
    public static int ClienteId(this ClaimsPrincipal claims)
    {
        try
        {
            var value = claims?.FindFirst("ClienteId")?.Value;
            return int.Parse(value);
        }
        catch
        {
            return 0;
        }
    }
}
