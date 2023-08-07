using Hkn.Application.Modules.Signatures.Interfaces;
using Hkn.Module.Signatures.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Module.Signatures;

public static class DependencyInjection
{
    public static IServiceCollection AddModuleSignatures(this IServiceCollection services)
    {
        _ = services.AddScoped<ISignaturesService, SignaturesService>();

        return services;
    }
}
