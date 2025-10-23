using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Module.Taches.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Module.Taches;
public static class DependencyInjection
{
    public static IServiceCollection AddModuleTaches(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());  //_ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddScoped<ITachesService, TachesService>();

        return services;
    }
}
