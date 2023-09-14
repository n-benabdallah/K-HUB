using AutoMapper;
using Hkn.Application.Modules.Documents.Models;
using Hkn.Presentation.DTOs.Commun;
using Hkn.Presentation.DTOs.Modules.Notes;

namespace Hkn.Presentation.DTOs.Profiles;

public class DocumentProfile : Profile
{
    public DocumentProfile()
    {
        _ = CreateMap<DocumentDTO, Document>()
            .ForMember(m => m.Id, dto => dto.Ignore())
            .ConfigureAuditable()
            .ConfigureSupprimable()
            .ReverseMap();
    }
}
