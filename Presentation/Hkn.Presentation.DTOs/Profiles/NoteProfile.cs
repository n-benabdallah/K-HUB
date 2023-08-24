using AutoMapper;
using Hkn.Application.Modules.Notes.Models;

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