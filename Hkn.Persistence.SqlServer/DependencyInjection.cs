using Hkn.Application.Common;
using Hkn.Persistence.SqlServer.Context;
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
        _ = services.AddDbContext<HokenDbContext>(options =>
        {
            _ = options.UseSqlServer(connectionString, b => b.MigrationsAssembly(typeof(HokenDbContext).Assembly.FullName));
            _ = options.EnableSensitiveDataLogging(enableSensitiveDataLogging);
        }, ServiceLifetime.Transient);

        _ = services.AddScoped<IHokenDbContext>(provider =>
        {
            return provider.GetService<HokenDbContext>();
        });

        return services;
    }
}