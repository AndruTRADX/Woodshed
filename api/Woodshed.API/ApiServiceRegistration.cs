using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Woodshed.API.ExceptionHandlers;
using Woodshed.API.Filters;
using Woodshed.API.Middleware;
using Woodshed.Application.Constants.Limits;

namespace Woodshed.API;

public static class ApiServiceRegistration
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddControllers(options =>
        {
            options.Filters.Add<NoContentFilter>();
        })
        .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        services.AddProblemDetails();
        services.AddExceptionHandler<NotFoundExceptionHandler>();
        services.AddExceptionHandler<BadRequestExceptionHandler>();
        services.AddExceptionHandler<UnauthorizedExceptionHandler>();
        services.AddExceptionHandler<ForbiddenExceptionHandler>();
        services.AddExceptionHandler<UnprocessableContentHandler>();
        services.AddExceptionHandler<DbUpdateExceptionHandler>();
        services.AddExceptionHandler<ValidationExceptionHandler>();

        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddSingleton<IAuthorizationMiddlewareResultHandler, UnauthorizedMiddleware>();

        services.Configure<FormOptions>(opt =>
        {
            opt.MultipartBodyLengthLimit = UploadLimits.MaxPhotoBytes;
        });

        return services;
    }
}