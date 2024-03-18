using AutoMapper;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Features;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Models;

namespace Hkn.Application.Modules.LiaisonsTaches.Taches.Mappings;
public class TacheProfile : Profile
{
    public TacheProfile()
    {
        _ = CreateMap<Tache, CreerTacheCommand>()
            .ReverseMap();
    }
}
