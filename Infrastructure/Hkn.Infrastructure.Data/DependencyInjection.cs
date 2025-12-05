using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Infrastructure.Data.Helpers;
using Hkn.Infrastructure.Data.Siren.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Infrastructure.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureData(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly()); //_ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddHttpClient<IApiHelper, ApiHelper>(); // ou AddTransient<IApiHelper, ApiHelper>()            
        _ = services.AddScoped<ISirenService, SirenService>();

        return services;
    }
}