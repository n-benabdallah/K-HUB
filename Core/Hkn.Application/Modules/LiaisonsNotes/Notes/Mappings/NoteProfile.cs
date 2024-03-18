using AutoMapper;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Features;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Models;

namespace Hkn.Application.Modules.LiaisonsNotes.Notes.Mappings;
public class NoteProfile : Profile
{
    public NoteProfile()
    {
        _ = CreateMap<Note, CreerNoteCommand>()
            .ReverseMap();
    }
}
