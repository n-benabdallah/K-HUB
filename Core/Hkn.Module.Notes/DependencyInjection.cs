using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Module.Notes.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Module.Notes;
public static class DependencyInjection
{
    public static IServiceCollection AddModuleNotes(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());  //_ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddScoped<INotesService, NotesService>();

        return services;
    }
}
