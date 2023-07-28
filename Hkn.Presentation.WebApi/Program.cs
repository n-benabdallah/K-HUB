using Hkn.Application.Mediators.Notes;
using Hkn.Domain;
using Hkn.Persistence.SqlServer.Extensions;
using Hkn.Presentation.WebApi.Data;
using Hkn.Presentation.WebApi.Extensions;
using Hkn.Presentation.WebApi.Hubs;
using Hkn.Presentation.WebApi.Options;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.HttpOverrides;
using Serilog;
using System.Text.Json.Serialization;

var appName = "Hoken WebApi";
var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(configureLogger: (context, configuration) =>
{
    configuration.Enrich.WithProperty("ApplicationContext", appName)
        .Enrich.FromLogContext()
        .ReadFrom.Configuration(builder.Configuration);
});

builder.Services.AddHokenDbContext(
    builder.Configuration.GetConnectionString("Database Connection")!, 
    builder.Environment.IsDevelopment());

builder.Services.AddHokenAuthentication();
builder.Services.AddHokenAuthorization();

builder.Services.AddHokenServices();
builder.Services.AddHokenValidators();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreeNoteCommand>());

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
builder.Services.AddSignalR();
builder.Services.AddHokenMapping();

// TODO : ajouter du versioning ?
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        var cors = builder.Configuration.GetSection("CORS").Get<CORSOptions>();
        policy.WithOrigins(cors!.Allowed.Values.ToArray())
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

ILogger<Program> logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Applying migrations ({ApplicationContext})...", appName);
app.MigrateDbContext<HokenDbContext>((context, services) =>
{
    var logger = services.GetRequiredService<ILogger<HokenDbContext>>();

    new HokenDbContextSeed()
        .SeedAsync(context, services, logger)
        .Wait();
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseForwardedHeaders(new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
    });

    app.UseHttpsRedirection();
}

app.UseCors();

app.UseHealthChecks("/health-checks");

app.UseAuthorization();
app.UseHokenExceptionHandler();

app.MapHub<NoteHub>("/noteHub");
app.MapHub<ProjetHub>("/projetHub");
app.MapControllers();

app.Run();
