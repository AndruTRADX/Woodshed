using Microsoft.AspNetCore.SignalR;
using Woodshed.API.Hubs.Filters;

namespace Woodshed.API.Hubs;

public static class HubRegistration
{
    public static IServiceCollection AddHubs(this IServiceCollection services)
    {
        services.AddSingleton<HubRateLimitFilter>();
        services.AddSingleton<HubUserContextFilter>();
        services.AddSignalR(options =>
        {
            options.AddFilter<HubRateLimitFilter>();
            options.AddFilter<HubUserContextFilter>();
        });

        return services;
    }

    public static IEndpointRouteBuilder MapHubs(this IEndpointRouteBuilder app)
    {
        app.MapHub<PostCommentHub>("/hubs/comments");

        return app;
    }
}
