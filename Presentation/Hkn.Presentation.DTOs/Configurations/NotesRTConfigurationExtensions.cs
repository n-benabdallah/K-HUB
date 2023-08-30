using Hkn.Application.Modules.Notes.Enums;
using Hkn.Presentation.DTOs.Modules.Notes;
using Hkn.Presentation.DTOs.Temporaries.Projets;
using Hkn.Presentation.DTOs.Temporaries.Users;
using Reinforced.Typings.Fluent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Presentation.DTOs.Configurations;

public static class NotesRTConfigurationExtensions
{
    public static ConfigurationBuilder ConfigureNotes(this ConfigurationBuilder builder)
    {
        builder.ExportAsInterfaces(
            new Type[]
            {
                typeof(NoteDTO),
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
