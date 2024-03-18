using AutoMapper;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Models;
using Hkn.Domain.Modules.LiaisonsNotes.Notes.Entities;

namespace Hkn.Module.Notes.Mappings;
public class NoteProfile : Profile
{
    public NoteProfile()
    {
        _ = CreateMap<NoteEntity, Note>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ApplicationId))
            .ForMember(e => e.ExterneId, o => o.MapFrom(n => n.Id))
            .ReverseMap();
    }
}
