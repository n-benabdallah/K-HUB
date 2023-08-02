using Hkn.Application.Modules.Courriers.Interfaces;
using Hkn.Module.Courriers.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Module.Courriers;

public static class DependencyInjection
{
    public static IServiceCollection AddModuleCourriers(this IServiceCollection services)
    {
        _ = services.AddScoped<ICourriersService, CourriersService>();

        return services;
    }
}
