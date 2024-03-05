using Hkn.Application.Modules.Notes.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Module.Notes;
public static class DependencyInjection
{
    public static IServiceCollection AddModuleNotes(this IServiceCollection services)
    {
        _ = services.AddScoped<INotesService, NotesService>();

        return services;
    }
}
