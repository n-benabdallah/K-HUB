using AutoMapper;
using Hkn.Application.Modules.Documents.Models;
using Hkn.Domain.Modules.Documents.Entities;

namespace Hkn.Module.Documents.Profiles;

public class DocumentProfile : Profile
{
    public DocumentProfile()
    {
        _ = CreateMap<DocumentEntity, Document>()
            .ReverseMap();
    }
}
