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
            .ForMember(e => e.ModuleId, opt => opt.Ignore());

        _ = CreateMap<Relance, CreerRelanceCommand>()
            .ForMember(e => e.CoucheMetier, o => o.Ignore())
            .ForMember(e => e.CoucheMetierId, o => o.Ignore()) // TODO : vérifier pertinence du mapping (ignore? )
            .ForMember(e => e.Module, opt => opt.Ignore());
    }
}
