using AutoMapper;
using Hkn.Application.Modules.Documents.Models;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Presentation.DTOs.Commun;
using Hkn.Presentation.DTOs.Modules.Notes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
