using Elsa.Extensions;
using Hkn.Application.Common.Interfaces;
using Hkn.Infrastructure.Elsa.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Infrastructure.Elsa;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureElsa(this IServiceCollection services)
    {
        _ = services.AddElsa();

        _ = services.AddScoped<IElsaService, ElsaService>();

        return services;
    }
}
