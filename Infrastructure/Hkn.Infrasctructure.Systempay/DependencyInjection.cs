using Hkn.Infrasctructure.Systempay.Services;
using Hkn.Module.Transactions.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Infrasctructure.Systempay;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureSystempay(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());  //_ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddScoped<ISystempayService, SystempayService>();

        return services;
    }
}
