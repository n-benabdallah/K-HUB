using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Module.Taches.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Module.Taches;

public static class DependencyInjection
{
    public static IServiceCollection AddModuleTaches(this IServiceCollection services)
    {
        _ = services.AddScoped<ITachesService, TachesService>();

        return services;
    }
}
