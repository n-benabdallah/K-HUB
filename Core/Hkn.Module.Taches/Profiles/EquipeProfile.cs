using AutoMapper;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;

namespace Hkn.Module.Taches.Profiles;

public class EquipeProfile : Profile
{
    public EquipeProfile()
    {
        _ = CreateMap<EquipeEntity, Equipe>()
        .ReverseMap();
    }
}
