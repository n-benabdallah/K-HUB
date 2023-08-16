using Hkn.Application.Common;
using Hkn.Persistence.SqlServer.Context;
using Hkn.Persistence.SqlServer.Interceptors;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Persistence.SqlServer;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistenceSqlServer(
            this IServiceCollection services,
            string connectionString,
            bool enableSensitiveDataLogging = false)
    {
        _ = services.AddDbContext<HokenDbContext>((serviceProvider, options) =>
        {
            _ = options.UseSqlServer(connectionString, 
                b => b.MigrationsAssembly(typeof(HokenDbContext).Assembly.FullName));
            _ = options.EnableSensitiveDataLogging(enableSensitiveDataLogging);

            _ = options.AddInterceptors(
                new SoftDeleteInterceptor(
                    serviceProvider.GetRequiredService<IHokenDbContext>(),
                    serviceProvider.GetRequiredService<IHttpContextAccessor>())
                    );

        }, ServiceLifetime.Scoped);

        _ = services.AddScoped<IHokenDbContext>(provider =>
        {
            return provider.GetRequiredService<HokenDbContext>();
        });

        return services;
    }
}