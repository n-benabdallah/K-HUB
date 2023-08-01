using Hkn.Application.Temporaries.Projets.Enums;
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
                typeof(NoteDTO),
                typeof(ProjetDTO),
                typeof(UserDTO),
            },
            conf => conf.WithPublicProperties().DontIncludeToNamespace());

        builder.ExportAsEnums(
            new Type[]
            {
                typeof(StatusEnum),
                typeof(SeverityEnum),
                typeof(AccessLevelEnum),
            },
            conf => conf.DontIncludeToNamespace());
    }
}