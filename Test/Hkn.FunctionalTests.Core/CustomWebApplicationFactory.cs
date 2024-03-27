using Hkn.Infrastructure.SqlServer;
using Hkn.Infrastructure.SqlServer.Interceptors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Data.Common;
using static Hkn.FunctionalTests.Core.TestSetUp;

namespace Hkn.FunctionalTests.Core;
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly DbConnection _connection;

    public CustomWebApplicationFactory(DbConnection connection)
    {
        _connection = connection;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _ = builder.ConfigureTestServices(services =>
        {
            _ = services
                .RemoveAll<DbContextOptions<HokenDbContext>>()
                .AddDbContext<HokenDbContext>((serviceProvider, options) =>
                {
                    _ = options.UseSqlServer(_connection);

                    _ = options.AddInterceptors(
                        new AuditableInterceptor(),
                        new TrimInterceptor()
                        );
                });
        });
    }
}