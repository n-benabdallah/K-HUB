using Hkn.Application.Temporaries.Projets.Profiles;
using Hkn.Infrastructure.Gouv.Profiles;
using Hkn.Module.Documents.Profiles;
using ApplicationNotesProfile = Hkn.Presentation.DTOs.Profiles.NoteProfile;
using ModelNotesProfile = Hkn.Module.Notes.Profiles.NoteProfile;
using ModelTachesProfile = Hkn.Module.Taches.Profiles.TacheProfile;

namespace Hkn.Presentation.WebApi.Extensions;

public static class IServiceCollectionMappingExtensions
{
    public static IServiceCollection AddHokenMapping(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(config =>
        {
            config.AllowNullCollections = true;
        },
        typeof(ApplicationNotesProfile).Assembly,
        typeof(ModelNotesProfile).Assembly,
        typeof(ModelTachesProfile).Assembly,
        typeof(ProjetProfile).Assembly,
        typeof(AdresseProfile).Assembly,
        typeof(DocumentProfile).Assembly);

        return services;
    }
}