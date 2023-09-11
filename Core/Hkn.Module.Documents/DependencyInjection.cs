using Hkn.Application.Modules.Documents.Interfaces;
using Hkn.Module.Documents.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Module.Documents;

public static class DependencyInjection
{
    public static IServiceCollection AddModuleDocuments(
        this IServiceCollection services)
    {
        _ = services.AddScoped<IDocumentsService, DocumentsService>();

        return services;
    }
}
