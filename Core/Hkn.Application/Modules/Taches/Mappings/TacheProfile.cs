using AutoMapper;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Mappings;
public class TacheProfile : Profile
{
    public TacheProfile()
    {
        _ = CreateMap<Tache, CreerTacheCommand>()
            .ReverseMap();
    }
}
