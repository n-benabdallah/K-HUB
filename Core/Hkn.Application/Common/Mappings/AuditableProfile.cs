using AutoMapper;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.Modules.Notes.Mappings;
public class AuditableProfile : Profile
{
    public AuditableProfile()
    {
        _ = CreateMap<IAuditable, IAuditable>()
            .ReverseMap();
    }
}
