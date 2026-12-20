using System.Security.Claims;

namespace Woodshed.Infrastructure.Identity;

public sealed class HubUserContext
{
    public ClaimsPrincipal? User { get; set; }
}
