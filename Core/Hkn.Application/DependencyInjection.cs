using Hkn.Application.Modules.Notes.Mappings;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(config =>
        {
            config.AllowNullCollections = true;
        },
        typeof(NoteProfile).Assembly);
        return services;
    }
}
