using AutoMapper;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;

namespace Hkn.Application.Modules.Relances.Mappings;
public class LiaisonRelanceProfile : Profile
{
    public LiaisonRelanceProfile() 
    {
        _ = CreateMap<LiaisonRelanceEntity, LiaisonRelance>()
            .ReverseMap();

        _ = CreateMap<CreerRelanceCommand, LiaisonRelance>()
            .ForMember(e => e.Relance, o => o.MapFrom(n => n))
            .ReverseMap();
    }
}
