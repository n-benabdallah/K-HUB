using Hkn.Domain;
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
            options.UseSqlServer(connectionString);
            options.EnableSensitiveDataLogging(enableSensitiveDataLogging);
        });

        return services;
    }
}