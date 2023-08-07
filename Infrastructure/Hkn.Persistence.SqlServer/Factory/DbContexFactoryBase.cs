using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Hkn.Persistence.SqlServer.Factory;
internal abstract class DesignTimeDbContextFactoryBase<TContext> : IDesignTimeDbContextFactory<TContext> where TContext : DbContext
{
    private readonly string _connectionStringName = "Database Connection";
    private readonly string _aspNetCoreEnvironment = "ASPNETCORE_ENVIRONMENT";

    public TContext CreateDbContext(string[] args)
    {
        string basePath = Directory.GetCurrentDirectory() + string.Format("{0}..{0}Hkn.Presentation.WebApi", Path.DirectorySeparatorChar);
        Console.WriteLine(basePath);
        return Create(basePath, Environment.GetEnvironmentVariable(_aspNetCoreEnvironment));
    }

    protected abstract TContext CreateNewInstance(DbContextOptions<TContext> options);

    private TContext Create(string basePath, string environmentName)
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json")
            // TODO à changer
            .AddJsonFile($"appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        string connectionString = configuration.GetConnectionString(_connectionStringName);

        return Create(connectionString);
    }

    private TContext Create(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException($"Connection string '{_connectionStringName}' is null or empty.", nameof(connectionString));
        }

        Console.WriteLine($"DesignTimeDbContextFactoryBase.Create(string): Connection string: '{connectionString}'.");

        DbContextOptionsBuilder<TContext> optionsBuilder = new DbContextOptionsBuilder<TContext>();

        _ = optionsBuilder.UseSqlServer(connectionString, b => b.MigrationsAssembly(typeof(HokenDbContext).Assembly.FullName));
        _ = optionsBuilder.EnableSensitiveDataLogging();

        return CreateNewInstance(optionsBuilder.Options);
    }
}