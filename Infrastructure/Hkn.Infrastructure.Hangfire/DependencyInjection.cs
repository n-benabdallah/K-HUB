using Hangfire;
using Hangfire.SqlServer;
using Hkn.Application.Common.Interfaces;
using Hkn.Infrastructure.Hangfire.Services;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Infrastructure.Hangfire;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureHangfire(this IServiceCollection services, IConfiguration configuration)
    {
        _ = services.AddHangfire(conf =>
        {

            _ = conf.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseFilter(new AutomaticRetryAttribute { Attempts = 2, OnAttemptsExceeded = AttemptsExceededAction.Fail })
            .UseStorage(
                new SqlServerStorage(configuration.GetConnectionString("Hangfire Database"), new SqlServerStorageOptions
                {
                    SchemaName = "Hangfire"
                })); 
        });

        _ = services.AddHangfireServer(options => { });

        _ = services.AddTransient<IHangfireService, HangfireService>();

        return services;
    }

    public static IEndpointRouteBuilder MapRouteInfrastructureHangfire(this IEndpointRouteBuilder builder, string hangfireRoute = "/hangfire")
    {
        builder.MapHangfireDashboard(hangfireRoute);

        return builder;
    }
}
