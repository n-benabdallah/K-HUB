using AutoMapper;
using Hkn.Application.Common.Models;

namespace Hkn.Application.Modules.Notes.Mappings;
public class AuditableProfile : Profile
{
    public AuditableProfile()
    {
        _ = CreateMap<IAuditable, IAuditable>()
            .ReverseMap();
    }
}
