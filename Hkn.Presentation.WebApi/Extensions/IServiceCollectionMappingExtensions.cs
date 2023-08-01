using Hkn.Application.Modules.Notes.Models;
using Hkn.Presentation.WebApi.Profiles;

namespace Hkn.Presentation.WebApi.Extensions
{
    public static class IServiceCollectionMappingExtensions
    {
        public static IServiceCollection AddHokenMapping(this IServiceCollection services)
        {
            services.AddAutoMapper(config =>
            {
                config.AllowNullCollections = true;
            },  typeof(NoteProfile).Assembly, typeof(Hkn.Module.Notes.Profiles.NoteProfile).Assembly);

            return services;
        }
    }
}
