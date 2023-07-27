using Hkn.Module.Notes.Services;

namespace Hkn.Presentation.WebApi.Extensions
{
    public static class IServiceCollectionServicesExtensions
    {
        public static IServiceCollection AddHokenServices(this IServiceCollection services)
        {
            services.AddTransient<INotesServices, NotesService>();
            services.AddTransient<IProjetsServices, ProjetsService>();
            services.AddTransient<IUsersService, UsersService>();

            return services;
        }
    }
}
