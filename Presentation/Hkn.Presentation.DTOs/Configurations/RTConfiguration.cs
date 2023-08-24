using Hkn.Application.Common.Enums;
using Hkn.Application.Modules.Taches.Enums;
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
                typeof(ProcedureDTO),
                typeof(ProjetDTO),
                typeof(TacheDTO),
                typeof(UserDTO),
            },
            conf => conf.WithPublicProperties().DontIncludeToNamespace());

        builder.ExportAsEnums(
            new Type[]
            {
                typeof(StatusEnum),
                typeof(SeverityEnum),
                typeof(AccessLevelEnum),
                typeof(TacheTypeEnum),
            },
            conf => conf.DontIncludeToNamespace());
    }
}