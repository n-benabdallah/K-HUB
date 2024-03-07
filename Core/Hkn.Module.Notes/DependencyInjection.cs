using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Module.Notes.Mappings;
using Hkn.Module.Notes.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Module.Notes;
public static class DependencyInjection
{
    public static IServiceCollection AddModuleNotes(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(config =>
        {
            config.AllowNullCollections = true;
        },
        typeof(NoteProfile).Assembly);

        _ = services.AddScoped<INotesService, NotesService>();

        return services;
    }
}
