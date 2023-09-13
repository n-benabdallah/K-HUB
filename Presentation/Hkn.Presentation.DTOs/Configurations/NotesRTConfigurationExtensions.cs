using Hkn.Application.Modules.Notes.Enums;
using Hkn.Presentation.DTOs.Modules.Notes;
using Reinforced.Typings.Fluent;

namespace Hkn.Presentation.DTOs.Configurations;

public static class NotesRTConfigurationExtensions
{
    public static ConfigurationBuilder ConfigureNotes(this ConfigurationBuilder builder)
    {
        builder.ExportAsInterfaces(
            new Type[]
            {
                typeof(DocumentDTO),
            },
            conf => conf.WithPublicProperties().DontIncludeToNamespace());

        builder.ExportAsEnums(
            new Type[]
            {
                typeof(NoteStatut),
                typeof(NoteCriticite),
                typeof(NoteVisibilite),
            },
            conf => conf.DontIncludeToNamespace());

        return builder;
    }
}
