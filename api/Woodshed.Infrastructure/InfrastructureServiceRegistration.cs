using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Woodshed.Application.Contracts.Caching;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Contracts.Photos;
using Woodshed.Application.Contracts.Videos;
using Woodshed.Infrastructure.Caching;
using Woodshed.Infrastructure.Identity;
using Woodshed.Infrastructure.Options;
using Woodshed.Infrastructure.Persistence;
using Woodshed.Infrastructure.Persistence.Repositories;
using Woodshed.Infrastructure.Photos;
using Woodshed.Infrastructure.Videos;

namespace Woodshed.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>();

        services.AddHttpContextAccessor();

        services.AddScoped(typeof(IAsyncRepository<>), typeof(RepositoryBase<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Photos
        services.Configure<CloudinarySettings>(configuration.GetSection("CloudinarySettings"));
        services.AddScoped<IPhotoService, PhotoService>();
        services.AddSingleton<IImageInspector, SkiaImageInspector>();

        // Videos
        services.AddScoped<IVideoService, VideoService>();

        // Identity
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserAccountService, UserAccountService>();
        services.AddScoped<IUserAccessor, UserAccessor>();
        services.AddScoped<HubUserContext>();

        // Caching
        services.AddMemoryCache();
        services.AddSingleton<ICacheService, CacheService>();

        return services;
    }
}
