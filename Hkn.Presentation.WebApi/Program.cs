using Hkn.Application.Mediators;
using Hkn.Persistence.SqlServer.Extensions;
using Hkn.Presentation.WebApi.Extensions;
using Hkn.Presentation.WebApi.Hubs;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(configureLogger: (context, configuration) =>
{
    configuration.Enrich.WithProperty("ApplicationContext", "Hoken WebApi")
        .Enrich.FromLogContext()
        .ReadFrom.Configuration(builder.Configuration);
});

builder.Services.AddHokenDbContext(
    builder.Configuration.GetConnectionString("Database Connection")!, 
    builder.Environment.IsDevelopment());

builder.Services.AddHokenAuthentication();
builder.Services.AddHokenAuthorization();

builder.Services.AddHokenServices();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreeNoteCommand>());

builder.Services.AddControllers();
builder.Services.AddSignalR();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapHub<NoteHub>("/notHub");
app.MapControllers();

app.Run();
