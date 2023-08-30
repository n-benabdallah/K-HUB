using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Presentation.DTOs.Modules.Notes;
using Hkn.Presentation.DTOs.Modules.Taches;
using Hkn.Presentation.DTOs.Temporaries.Projets;
using Hkn.Presentation.DTOs.Temporaries.Users;
using Reinforced.Typings.Ast.TypeNames;
using Reinforced.Typings.Fluent;

namespace Hkn.Presentation.DTOs.Configurations;

public static partial class ReinforcedTypingsConfiguration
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
                typeof(ProjetDTO),
                typeof(UserDTO),
            },
            conf => conf.WithPublicProperties().DontIncludeToNamespace());

        builder.ConfigureNotes();
        builder.ConfigureTaches();
    }
}