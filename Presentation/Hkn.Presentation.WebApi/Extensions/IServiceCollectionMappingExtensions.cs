using ApplicationNotesProfile = Hkn.Presentation.DTOs.Profiles.NoteProfile;
using DtoNotesProfile = Hkn.Module.Notes.Profiles.NoteProfile;

namespace Hkn.Presentation.WebApi.Extensions;

public static class IServiceCollectionMappingExtensions
{
    public static IServiceCollection AddHokenMapping(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(config =>
        {
            config.AllowNullCollections = true;
        }, typeof(ApplicationNotesProfile).Assembly, typeof(DtoNotesProfile).Assembly);

        return services;
    }
}