using AutoMapper;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Modules.Relances.Enums;

namespace Hkn.Application.Modules.Relances.Mappings;
public class LiaisonRelanceProfile : Profile
{
    public LiaisonRelanceProfile()
    {
        _ = CreateMap<LiaisonRelanceEntity, LiaisonRelance>()
            .ForMember(e => e.Relance, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<CreerRelanceCommand, LiaisonRelance>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ExterneSystemeId, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.Relance, o => o.MapFrom(n => n));

        _ = CreateMap<LiaisonRelanceCoucheMetier, LiaisonRelanceCoucheMetierEnum>()
            .ReverseMap();

        _ = CreateMap<LiaisonRelanceExterneSysteme, LiaisonRelanceExterneSystemeEnum>()
            .ReverseMap();
    }
}
