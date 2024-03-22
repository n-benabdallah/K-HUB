using AutoMapper;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;

namespace Hkn.Module.Relances.Mappings;
public class RelanceProfile : Profile
{
    public RelanceProfile()
    {
        _ = CreateMap<RelanceEntity, Relance>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ApplicationId))
            .ForMember(e => e.ExterneId, o => o.MapFrom(n => n.Id))
            .ReverseMap();
    }
}

