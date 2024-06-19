using Hkn.Application.Common.Interfaces;
using Hkn.Infrastructure.SqlServer.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Infrastructure.SqlServer;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureSqlServer(
            this IServiceCollection services,
            string connectionString,
            bool enableSensitiveDataLogging = false)
    {
        _ = services.AddDbContext<HokenDbContext>((serviceProvider, options) =>
        {
            _ = options.UseLazyLoadingProxies();
            _ = options.UseSqlServer(connectionString,
                b => b.MigrationsAssembly(typeof(HokenDbContext).Assembly.FullName));
            _ = options.EnableSensitiveDataLogging(enableSensitiveDataLogging);

            _ = options.AddInterceptors(
                new AuditableInterceptor(),
                new AuditableUserInterceptor(),
                new TrimInterceptor()
                );

        }, ServiceLifetime.Scoped);

        _ = services.AddScoped<IHokenDbContext>(provider =>
        {
            return provider.GetRequiredService<HokenDbContext>();
        });

        return services;
    }
}