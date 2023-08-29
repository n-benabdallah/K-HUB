using AutoMapper;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;

namespace Hkn.Module.Taches.Profiles;

public class MembreProfile : Profile
{
    public MembreProfile()
    {
        _ = CreateMap<MembreEntity, Membre>()
        .ReverseMap();
    }
}
