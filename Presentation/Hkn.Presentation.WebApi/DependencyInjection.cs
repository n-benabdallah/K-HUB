using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text.Json.Serialization;

namespace WebApi;

public static class DependencyInjection
{
    public static IServiceCollection AddWepApi(this IServiceCollection services)
    {
        _ = services.AddControllers()
            .AddJsonOptions(opts =>
            {
                JsonStringEnumConverter enumConverter = new();
                opts.JsonSerializerOptions.Converters.Add(enumConverter);
                opts.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });

        _ = services.AddEndpointsApiExplorer();
        _ = services.AddSwaggerGen(c =>
        {
            c.EnableAnnotations();
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "Hkn.Presentation.WebApi",
                Description = "API HOKEN",
            });

            string wml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, wml));
        });

        // Si DEV
        _ = services.AddCors(options =>
        {
            options.AddDefaultPolicy(
                builder =>
                {
                    _ = builder
                        .AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .WithOrigins("http://localhost:63701");
                });
        });

        return services;
    }
}
