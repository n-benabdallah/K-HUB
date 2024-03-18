using AutoMapper;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Models;
using Hkn.Domain.Modules.LiaisonsTaches.Taches.Entities;

namespace Hkn.Module.Taches.Mappings;
public class TacheProfile : Profile
{
    public TacheProfile()
    {
        _ = CreateMap<TacheEntity, Tache>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ApplicationId))
            .ForMember(e => e.ExterneId, o => o.MapFrom(n => n.Id))
            .ReverseMap();
    }
}
