using AutoMapper;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;

namespace Hkn.Module.Taches.Mappings;
public class TacheProfile : Profile
{
    public TacheProfile()
    {
        _ = CreateMap<TacheEntity, Tache>()
            .ReverseMap();
    }
}
