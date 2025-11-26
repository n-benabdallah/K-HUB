using Hkn.Application;
using Hkn.Infrasctructure.Systempay;
using Hkn.Infrastructure.Data;
using Hkn.Infrastructure.Hangfire;
using Hkn.Infrastructure.SqlServer;
using Hkn.Infrastructure.XmlSepaGenerator;
using Hkn.Module.Notes;
using Hkn.Module.Relances;
using Hkn.Module.Taches;
using Hkn.Module.Transactions;
using Microsoft.EntityFrameworkCore;
using WebApi;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

_ = builder.Services
    .AddWepApi()
    .AddInfrastructureSqlServer(
        builder.Configuration.GetConnectionString("Database Connection")!,
        builder.Environment.IsDevelopment())
    .AddInfrastructureHangfire(builder.Configuration)
    .AddApplication()
    .AddModuleNotes()
    .AddModuleTaches()
    .AddModuleRelances()
    .AddModuleTransactions()
    .AddInfrastructureData()
    .AddInfrastructureSystempay()
    .AddInfrastructureXmlSepaGenerator();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.

_ = app.UseCors();

if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}

using (IServiceScope serviceScope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope())
{
    HokenDbContext? context = serviceScope.ServiceProvider.GetService<HokenDbContext>();
    if (context != null && !context.Database.EnsureCreated())
    {
        try
        {
            context.Database.Migrate();
        }
        catch
        {
            // Log errors or do anything you think it's needed
            throw;
        }
    }
}

_ = app.UseHttpsRedirection();
_ = app.UseRouting();

_ = app.UseAuthorization();

_ = app.MapControllers();

_ = app.UseEndpoints(routes =>
{
    _ = routes.MapRouteInfrastructureHangfire("/hangfire");
});

app.Run();

public partial class Program { }
