using Hkn.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Persistence.SqlServer.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static IServiceCollection AddHokenDbContext(
            this IServiceCollection services, 
            string connectionString, 
            bool enableSensitiveDataLogging = false)
        {
            services.AddDbContext<HokenDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
                options.EnableSensitiveDataLogging(enableSensitiveDataLogging);
            });

            return services;
        }
    }
}
