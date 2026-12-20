using Microsoft.AspNetCore.SignalR;
using Woodshed.Infrastructure.Identity;

namespace Woodshed.API.Hubs.Filters;

public sealed class HubUserContextFilter : IHubFilter
{
    public ValueTask<object?> InvokeMethodAsync(
        HubInvocationContext invocationContext,
        Func<HubInvocationContext, ValueTask<object?>> next)
    {
        SetUser(invocationContext.ServiceProvider, invocationContext.Context);
        return next(invocationContext);
    }

    public Task OnConnectedAsync(HubLifetimeContext context, Func<HubLifetimeContext, Task> next)
    {
        SetUser(context.ServiceProvider, context.Context);
        return next(context);
    }

    private static void SetUser(IServiceProvider services, HubCallerContext caller)
    {
        services.GetRequiredService<HubUserContext>().User = caller.User;
    }
}
