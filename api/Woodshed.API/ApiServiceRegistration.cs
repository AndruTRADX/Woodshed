using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Woodshed.API.ExceptionHandlers;
using Woodshed.API.Filters;
using Woodshed.API.Security;
using Woodshed.Application.Constants.Limits;
using Woodshed.Application.Models.Response.Common;

namespace Woodshed.API;

public static class ApiServiceRegistration
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddControllers(options =>
        {
            options.Filters.Add<NoContentFilter>();
        })
        .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
        .ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(entry => entry.Value?.Errors.Count > 0)
                    .ToDictionary(
                        entry => entry.Key,
                        entry => entry.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

                return new BadRequestObjectResult(
                    new ApiResponse<object>("Validation Error", "One or more validation errors occurred.", errors));
            };
        });

        services.AddProblemDetails();
        services.AddExceptionHandler<ExpectedExceptionHandler>();
        services.AddExceptionHandler<ValidationExceptionHandler>();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddSingleton<IAuthorizationMiddlewareResultHandler, UnauthorizedResultHandler>();

        services.Configure<FormOptions>(opt =>
        {
            opt.MultipartBodyLengthLimit = UploadLimits.MaxPhotoBytes;
        });

        return services;
    }
}