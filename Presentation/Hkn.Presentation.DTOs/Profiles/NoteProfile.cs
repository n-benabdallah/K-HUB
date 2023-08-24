using AutoMapper;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Presentation.DTOs.Modules.Notes;

namespace Hkn.Presentation.DTOs.Profiles;

public class NoteProfile : Profile
{
    public NoteProfile()
    {
        _ = CreateMap<NoteDTO, Note>()
            .ForMember(m => m.CreationDate, dto => dto.Ignore())
            .ReverseMap();
    }
}