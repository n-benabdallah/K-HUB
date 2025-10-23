using Hkn.Module.Relances.Interfaces;
using Hkn.Module.Relances.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Module.Relances;
public static class DependencyInjection
{
    public static IServiceCollection AddModuleRelances(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());  //_ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddScoped<IRelancesService, RelancesService>();
        _ = services.AddScoped<ILiensHangfireRelancesService, LiensHangfireRelancesService>();

        return services;
    }
}
