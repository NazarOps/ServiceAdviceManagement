using System.Security.Claims;
using ServiceAdviceManagement.Application;

namespace ServiceAdviceManagement.API;

public static class CurrentUserResolver
{
    // Claims are rebuilt by authentication from the active database account on every request.
    public static CurrentUser Get(ClaimsPrincipal principal) => new(
        Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!),
        principal.FindFirstValue(ClaimTypes.Name)!, principal.FindFirstValue(ClaimTypes.Role)!,
        Guid.TryParse(principal.FindFirstValue("dealership_id"), out var dealerId) ? dealerId : null);
}
