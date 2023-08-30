using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Presentation.DTOs.Modules.Taches;
using Reinforced.Typings.Fluent;

namespace Hkn.Presentation.DTOs.Configurations;

public static class TachesRTConfigurationExtensions
{
    public static ConfigurationBuilder ConfigureTaches(this ConfigurationBuilder builder)
    {
        builder.ExportAsInterfaces(
            new Type[]
            {
                typeof(TacheDTO),
                typeof(ProcedureDTO),
                typeof(EquipeDTO),
                typeof(MembreDTO),
            },
            conf => conf.WithPublicProperties().DontIncludeToNamespace());

        builder.ExportAsEnums(
            new Type[]
            {
                typeof(TacheType),
                typeof(TacheStatut),
                typeof(TacheCriticite),
                typeof(TacheVisibilite),
                typeof(MembreRole)
            },
            conf => conf.DontIncludeToNamespace());

        return builder;
    }
}
