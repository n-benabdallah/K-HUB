using Hkn.Application.Common.Interfaces;
using Hkn.Infrastructure.Pdf.Options;
using Hkn.Infrastructure.Pdf.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Hkn.Infrastructure.Pdf.Config;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddPdf(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<PdfOptions>? options = null)
    {
        services
            .Configure<PdfOptions>(configuration.GetSection(PdfOptions.ConfigurationName));

        services.AddScoped<IPdfService, PdfService>();

        return services;
    }
}
