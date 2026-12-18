using System.Security.Claims;

namespace Woodshed.Infrastructure.Security;

public sealed class HubUserContext
{
    public ClaimsPrincipal? User { get; set; }
}
