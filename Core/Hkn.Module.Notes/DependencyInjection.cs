using Hkn.Application.Modules.Notes.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using ModelNotesProfile = Hkn.Module.Notes.NoteProfile;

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
