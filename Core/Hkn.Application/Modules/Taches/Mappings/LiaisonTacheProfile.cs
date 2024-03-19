using AutoMapper;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.LiaisonsTaches.Entities;

namespace Hkn.Application.Modules.Taches.Mappings;
public class LiaisonTacheProfile : Profile
{
    public LiaisonTacheProfile()
    {
        _ = CreateMap<LiaisonTacheEntity, LiaisonTache>()
            .ReverseMap();

        _ = CreateMap<CreerTacheCommand, LiaisonTache>()
            .ReverseMap();
        _ = CreateMap<LiaisonTache, LiaisonTacheFiltre>()
            .ReverseMap();
    }
}
