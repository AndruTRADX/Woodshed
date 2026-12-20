using System.Reflection;
using AutoMapper.Extensions.ExpressionMapping;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Woodshed.Application.Behaviors;
using Woodshed.Application.Mappings;
using Woodshed.Application.Validation;

namespace Woodshed.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(x =>
        {
            x.AddExpressionMapping();
            x.AddProfile(new MappingProfiles());
        });
        ValidatorOptions.Global.PropertyNameResolver = (_, member, _) => member?.Name;
        ValidatorOptions.Global.DisplayNameResolver = (_, member, _) => member?.Name;
        ValidatorOptions.Global.LanguageManager = new ValidationMessages();
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
        });
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
