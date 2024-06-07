using AutoMapper;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Application.LienRelances.Enums;

namespace Hkn.Application.Modules.Relances.Mappings;
public class LienRelanceProfile : Profile
{
    public LienRelanceProfile()
    {
        _ = CreateMap<LienRelanceEntity, LienRelance>()
            .ForMember(e => e.Relance, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<CreerRelanceCommand, LienRelance>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.Relance, o => o.MapFrom(n => n))
            .ForMember(e => e.CreationUserId, opt => opt.Ignore())
            .ForMember(e => e.ModificationUserId, opt => opt.Ignore())
            .ForMember(e => e.SuppressionUserId, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<LienRelanceCoucheMetier, LienRelanceCoucheMetierEnum>()
            .ReverseMap();

        _ = CreateMap<LienRelanceModule, LienRelanceModuleEnum>()
            .ReverseMap();
    }
}
