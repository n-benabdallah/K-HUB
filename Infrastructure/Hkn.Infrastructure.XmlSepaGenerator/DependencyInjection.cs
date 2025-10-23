using Hkn.Infrastructure.XmlSepaGenerator.Services;
using Hkn.Module.Transactions.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Infrastructure.XmlSepaGenerator;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureXmlSepaGenerator(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());  //_ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddScoped<IXmlSepaGeneratorService, XmlSepaGeneratorService>();

        return services;
    }
}
