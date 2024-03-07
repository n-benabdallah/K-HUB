using AutoMapper;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Modules.Notes.Mappings;
public class NoteProfile : Profile
{
    public NoteProfile()
    {
        _ = CreateMap<Note, CreerNoteCommand>()
            .ReverseMap();
    }
}
