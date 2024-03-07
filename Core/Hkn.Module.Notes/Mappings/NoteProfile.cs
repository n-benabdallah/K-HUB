using AutoMapper;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.Notes.Entities;

namespace Hkn.Module.Notes.Mappings;
public class NoteProfile : Profile
{
    public NoteProfile()
    {
        _ = CreateMap<NoteEntity, Note>()
            .ReverseMap();
    }
}
