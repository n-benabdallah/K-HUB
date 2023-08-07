using AutoMapper;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Notes;

namespace Hkn.Module.Notes.Profiles;

public class NoteProfile : Profile
{
    public NoteProfile()
    {
        _ = CreateMap<NoteEntity, Note>()
            .ReverseMap();
    }
}
