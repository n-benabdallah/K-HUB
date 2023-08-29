using Hkn.Application.Modules.Procedures.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Module.Procedures.Services;
using Hkn.Module.Taches.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Module.Taches;

public static class DependencyInjection
{
    public static IServiceCollection AddModuleTaches(this IServiceCollection services)
    {
        _ = services.AddScoped<ITachesService, TachesService>();
        _ = services.AddScoped<IProceduresService, ProceduresService>();
        _ = services.AddScoped<IMembresService, MembresService>();

        return services;
    }
}
