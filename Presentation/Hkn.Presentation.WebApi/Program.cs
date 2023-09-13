using Hkn.Application;
using Hkn.Application.Common.Behaviors;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Infrastructure.Gouv;
using Hkn.Infrastructure.Pdf.Config;
using Hkn.Infrastructure.Nexus.Config;
using Hkn.Module.Documents;
using Hkn.Module.Notes;
using Hkn.Module.Taches;
using Hkn.Persistence.SqlServer;
using Hkn.Persistence.SqlServer.Context;
using Hkn.Presentation.WebApi.Data;
using Hkn.Presentation.WebApi.Extensions;
using Hkn.Presentation.WebApi.HealthChecks;
using Hkn.Presentation.WebApi.Hubs;
using Hkn.Presentation.WebApi.Options;
using MediatR;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Logging;
using Serilog;
using System.Diagnostics;
using System.Text.Json.Serialization;

string appName = "Hoken WebApi";
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(configureLogger: (context, configuration) =>
{
    _ = configuration.Enrich.WithProperty("ApplicationContext", appName)
        .Enrich.FromLogContext()
        .ReadFrom.Configuration(builder.Configuration);
});

builder.Services.AddPersistenceSqlServer(
    builder.Configuration.GetConnectionString("Database Connection")!,
    builder.Environment.IsDevelopment());

if (builder.Environment.IsDevelopment())
{
    IdentityModelEventSource.ShowPII = true;
}

builder.Services.AddHokenAuthentication();
builder.Services.AddHokenAuthorization();

builder.Services.AddPersistenceSqlServer(
        builder.Configuration.GetConnectionString("Database Connection")!,
        builder.Environment.IsDevelopment()
    );

builder.Services
    .AddApplication()
    .AddModuleNotes()
    .AddModuleTaches()
    .AddModuleDocuments();

builder.Services.AddGouvAddressClient();
builder.Services.AddGouvSirenClient();
builder.Services.AddGouvGeoRisquesClient();
builder.Services.AddPdf(builder.Configuration);
builder.Services.AddNexus();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<CreerNoteCommand>();
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>));
});

//builder.Services.AddGouvClients();

builder.Services.AddScoped<Stopwatch>();

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
builder.Services.AddHttpContextAccessor();
builder.Services.AddSignalR();
builder.Services.AddHokenMapping();

builder.Services.AddApiVersioning(setup =>
{
    setup.ReportApiVersions = true;
    setup.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0, "dev");
    setup.UnsupportedApiVersionStatusCode = 418;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks()
    .AddDbContextCheck<HokenDbContext>();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        CORSOptions? cors = builder.Configuration.GetSection("CORS").Get<CORSOptions>();
        _ = policy.WithOrigins(cors!.Allowed.Values.ToArray())
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

WebApplication app = builder.Build();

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
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}
else
{
    _ = app.UseForwardedHeaders(new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
    });

    _ = app.UseHttpsRedirection();
}

_ = app.UseCors();

_ = app.UseHealthChecks("/health-checks", new HealthCheckOptions
{
    ResponseWriter = HealthCheckResponse.WriteResponse
});
// TODO : Mapper pour pouvoir autoriser seulement les gens connecter avec un token à accéder au point

_ = app.UseAuthorization();
_ = app.UseHokenExceptionHandler();

_ = app.MapHub<NoteHub>("/hubs/note");
_ = app.MapHub<ProjetHub>("/hubs/projet");
_ = app.MapControllers();

app.Run();
