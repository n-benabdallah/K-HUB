using AutoMapper;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Application.LienTaches.Entities;
using Hkn.Domain.Application.LienTaches.Enums;

namespace Hkn.Application.Modules.Taches.Mappings;
public class LienTacheProfile : Profile
{
    public LienTacheProfile()
    {
        _ = CreateMap<LienTacheEntity, LienTache>()
            .ForMember(e => e.Tache, opt => opt.Ignore())
            .ForMember(e => e.LiensNotes, opt => opt.Ignore())
            .ReverseMap();

        _ = CreateMap<CreerTacheCommand, LienTache>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.Tache, o => o.MapFrom(n => n));

        _ = CreateMap<LienTacheCoucheMetier, LienTacheCoucheMetierEnum>()
            .ReverseMap();

        _ = CreateMap<LienTacheModule, LienTacheModuleEnum>()
            .ReverseMap();
    }
}
