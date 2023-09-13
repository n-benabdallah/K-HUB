using AutoMapper;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Presentation.DTOs.Commun;
using Hkn.Presentation.DTOs.Modules.Notes;

namespace Hkn.Presentation.DTOs.Profiles;

public class NoteProfile : Profile
{
    public NoteProfile()
    {
        _ = CreateMap<DocumentDTO, Note>()
            .ForMember(m => m.Id, dto => dto.Ignore())
            .ConfigureAuditable()
            .ConfigureSupprimable()
            .ReverseMap();
    }
}