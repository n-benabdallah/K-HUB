using AutoMapper;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;

namespace Hkn.Application.Modules.Relances.Mappings;
public class RelanceProfile : Profile
{
    public RelanceProfile()
    {
        _ = CreateMap<CreerRelanceCommand, Relance>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore())
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Frequence, o => o.MapFrom(n => n.Frequence))
            .ForMember(e => e.Methode, o => o.MapFrom(n => n.Methode))
            .ForMember(e => e.DebutDate, o => o.MapFrom(n => n.DebutDate))
            .ForMember(e => e.FinDate, o => o.MapFrom(n => n.FinDate));

        _ = CreateMap<Relance, CreerRelanceCommand>()
            .ForMember(e => e.CoucheMetier, o => o.Ignore())
            .ForMember(e => e.CoucheMetierId, o => o.Ignore()) 
            .ForMember(e => e.Module, opt => opt.Ignore())
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Frequence, o => o.MapFrom(n => n.Frequence))
            .ForMember(e => e.Methode, o => o.MapFrom(n => n.Methode))
            .ForMember(e => e.DebutDate, o => o.MapFrom(n => n.DebutDate))
            .ForMember(e => e.FinDate, o => o.MapFrom(n => n.FinDate));
    }
}
