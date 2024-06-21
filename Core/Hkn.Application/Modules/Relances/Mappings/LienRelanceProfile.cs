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
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.ModuleId))
            .ForMember(e => e.Module, o => o.MapFrom(n => n.Module))
            .ForMember(e => e.CoucheMetier, o => o.MapFrom(n => n.CoucheMetier))
            .ForMember(e => e.CoucheMetierId, o => o.MapFrom(n => n.CoucheMetierId))
            .ForMember(e => e.Relance, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId));

        _ = CreateMap<LienRelance, LienRelanceEntity>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.ModuleId))
            .ForMember(e => e.Module, o => o.MapFrom(n => n.Module))
            .ForMember(e => e.CoucheMetier, o => o.MapFrom(n => n.CoucheMetier))
            .ForMember(e => e.CoucheMetierId, o => o.MapFrom(n => n.CoucheMetierId))
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.CreationUserId, opt => opt.Ignore())
            .ForMember(e => e.ModificationUserId, opt => opt.Ignore())
            .ForMember(e => e.SuppressionUserId, opt => opt.Ignore());

        _ = CreateMap<CreerRelanceCommand, LienRelance>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore())
            .ForMember(e => e.Module, o => o.MapFrom(n => n.Module))
            .ForMember(e => e.CoucheMetier, o => o.MapFrom(n => n.CoucheMetier))
            .ForMember(e => e.CoucheMetierId, o => o.MapFrom(n => n.CoucheMetierId))
            .ForMember(e => e.Relance, o => o.MapFrom(n => n))
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.CreationUserId, opt => opt.Ignore())
            .ForMember(e => e.ModificationUserId, opt => opt.Ignore())
            .ForMember(e => e.SuppressionUserId, opt => opt.Ignore());

        _ = CreateMap<LienRelance, CreerRelanceCommand>()
            .ForMember(e => e.Statut, opt => opt.Ignore())
            .ForMember(e => e.Type, opt => opt.Ignore())
            .ForMember(e => e.Frequence, opt => opt.Ignore())
            .ForMember(e => e.Methode, opt => opt.Ignore())
            .ForMember(e => e.DebutDate, opt => opt.Ignore())
            .ForMember(e => e.FinDate, opt => opt.Ignore())
            .ForMember(e => e.CoucheMetier, o => o.MapFrom(n => n.CoucheMetier))
            .ForMember(e => e.CoucheMetierId, o => o.MapFrom(n => n.CoucheMetierId))
            .ForMember(e => e.Module, o => o.MapFrom(n => n.Module));

        _ = CreateMap<LienRelanceCoucheMetier, LienRelanceCoucheMetierEnum>()
            .ReverseMap();

        _ = CreateMap<LienRelanceModule, LienRelanceModuleEnum>()
            .ReverseMap();
    }
}
