using AutoMapper;
using Hkn.Application.Modules.LiaisonsNotes.Features;
using Hkn.Application.Modules.LiaisonsNotes.Models;
using Hkn.Application.Modules.LiaisonsTaches.Models;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Features;
using Hkn.Domain.Modules.LiaisonsTaches.Entities;

namespace Hkn.Application.Modules.LiaisonsTaches.Mappings;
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
