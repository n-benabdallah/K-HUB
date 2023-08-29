using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Temporaries.Projets.Interfaces;
using Hkn.Application.Temporaries.Projets.Services;
using Hkn.Application.Temporaries.Users.Interfaces;
using Hkn.Application.Temporaries.Users.Services;
using Hkn.Module.Notes.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hkn.Module.Notes;
public static class DependencyInjection
{
    public static IServiceCollection AddModuleNotes(this IServiceCollection services)
    {
        _ = services.AddScoped<INotesService, NotesService>();
        _ = services.AddScoped<IProjetsService, ProjetsService>();
        _ = services.AddScoped<IUsersService, UsersService>();

        return services;
    }
}
