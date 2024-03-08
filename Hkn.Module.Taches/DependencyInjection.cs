using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Module.Taches.Mappings;
using Hkn.Module.Taches.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Module.Taches;
public static class DependencyInjection
{
    public static IServiceCollection AddModuleTaches(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(config =>
        {
            config.AllowNullCollections = true;
        },
        typeof(TacheProfile).Assembly);

        //_ = services.AddScoped<ITachesService, TachesService>();

        return services;
    }
}
