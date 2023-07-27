using Hkn.Module.Notes.Models;
using Hkn.Presentation.DTOs;

namespace Hkn.Presentation.WebApi.Extensions
{
    public static class IServiceCollectionMappingExtensions
    {
        public static IServiceCollection AddHokenMapping(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(NoteDTO), typeof(Note));

            return services;
        }
    }
}
