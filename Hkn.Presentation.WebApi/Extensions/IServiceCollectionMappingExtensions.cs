using Hkn.Module.Notes.Models;
using Hkn.Presentation.DTOs;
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
            },  typeof(NoteProfile).Assembly, typeof(Note).Assembly);

            return services;
        }
    }
}
