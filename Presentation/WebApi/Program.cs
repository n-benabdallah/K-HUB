using Hkn.Application;
using Hkn.Module.Notes;
using Hkn.Infrastructure.SqlServer;
using Hkn.Application.Modules.Notes.Features;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructureSqlServer(
    builder.Configuration.GetConnectionString("Database Connection")!,
    builder.Environment.IsDevelopment());

builder.Services
    .AddApplication()
    .AddModuleNotes();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<CreerNoteCommand>();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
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

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
