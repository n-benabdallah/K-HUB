using Hkn.Application.Modules.LiaisonsNotes.Notes.Interfaces;
using Hkn.Module.Notes.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Module.Notes;
public static class DependencyInjection
{
    public static IServiceCollection AddModuleNotes(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddScoped<INotesService, NotesService>();

        return services;
    }
}
