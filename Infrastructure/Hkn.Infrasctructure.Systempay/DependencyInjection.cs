using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Infrasctructure.Systempay.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Infrasctructure.Systempay;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureSystempay(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddScoped<ISystempayService, SystempayService>();

        return services;
    }
}
