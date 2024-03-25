using Hkn.Application;
using Hkn.Infrastructure.SqlServer;
using Hkn.Module.Notes;
using Hkn.Module.Taches;
using Hkn.Module.Relances;
using Hkn.Infrastructure.Elsa;
using Microsoft.EntityFrameworkCore;
using WebApi;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

_ = builder.Services
    .AddWepApi()
    .AddInfrastructureSqlServer(
        builder.Configuration.GetConnectionString("Database Connection")!,
        builder.Environment.IsDevelopment())
    .AddApplication()
    .AddInfrastructureElsa()
    .AddModuleNotes()
    .AddModuleTaches()
    .AddModuleRelances();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.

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

_ = app.UseAuthorization();

_ = app.MapControllers();

app.Run();
