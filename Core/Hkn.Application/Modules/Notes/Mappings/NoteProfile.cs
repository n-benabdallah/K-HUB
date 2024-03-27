using AutoMapper;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Modules.Notes.Mappings;
public class NoteProfile : Profile
{
    public NoteProfile()
    {
        _ = CreateMap<CreerNoteCommand, Note>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ExterneId, opt => opt.Ignore())
            .ForMember(e => e.PublicationDate, opt => opt.Ignore());
    }
}
