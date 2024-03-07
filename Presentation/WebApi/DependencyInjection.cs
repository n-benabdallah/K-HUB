using MediatR;
using System.Reflection;

namespace WebApi;

public static class DependencyInjection
{
    public static IServiceCollection AddWepApi(this IServiceCollection services)
    {
        _ = services.AddControllers();

        _ = services.AddEndpointsApiExplorer();
        _ = services.AddSwaggerGen();

        return services;
    }
}
