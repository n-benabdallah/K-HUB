using MediatR;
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
            });



        _ = services.AddEndpointsApiExplorer();
        _ = services.AddSwaggerGen(c =>
        {
            c.EnableAnnotations();
        });

        return services;
    }
}
