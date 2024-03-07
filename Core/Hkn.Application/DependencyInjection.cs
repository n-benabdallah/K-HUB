using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(config =>
        {
            config.AllowNullCollections = true;
        }, Assembly.GetExecutingAssembly());

        _ = services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        return services;
    }
}
