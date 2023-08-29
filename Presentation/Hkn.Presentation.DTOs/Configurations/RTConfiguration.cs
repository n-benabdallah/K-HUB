using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Presentation.DTOs.Modules.Notes;
using Hkn.Presentation.DTOs.Modules.Taches;
using Hkn.Presentation.DTOs.Temporaries.Projets;
using Hkn.Presentation.DTOs.Temporaries.Users;
using Reinforced.Typings.Ast.TypeNames;
using Reinforced.Typings.Fluent;

namespace Hkn.Presentation.DTOs.Configurations;

public static class ReinforcedTypingsConfiguration
{
    public static void Configure(ConfigurationBuilder builder)
    {
        builder.Global(p => p.CamelCaseForProperties().UseModules());

        builder.Substitute(typeof(DateTime), new RtSimpleTypeName("Date"));
        builder.Substitute(typeof(DateTimeOffset), new RtSimpleTypeName("Date"));
        builder.Substitute(typeof(Guid), new RtSimpleTypeName("string"));
        builder.Substitute(typeof(TimeSpan), new RtSimpleTypeName("string"));

        builder.ExportAsInterfaces(
            new Type[]
            {
                typeof(AdresseDTO),
                typeof(NoteDTO),
                typeof(ProjetDTO),
                typeof(UserDTO),
            },
            conf => conf.WithPublicProperties().DontIncludeToNamespace());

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
                typeof(NoteStatut),
                typeof(NoteCriticite),
                typeof(NoteVisibilite),
                typeof(TacheType),
                typeof(TacheStatut),
                typeof(MembreRole)
            },
            conf => conf.DontIncludeToNamespace());
    }
}