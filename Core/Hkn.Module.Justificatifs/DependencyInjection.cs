using Hkn.Application.Modules.Justificatifs.Interfaces;
using Hkn.Module.Justificatifs.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Module.Justificatifs;

public static class DependencyInjection
{
    public static IServiceCollection AddModuleJustificatifs(this IServiceCollection services)
    {
        _ = services.AddScoped<IJustificatifsService, JustificatifsService>();

        return services;
    }
}
