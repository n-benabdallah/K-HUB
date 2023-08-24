using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Domain.Temporaries.Projets;

namespace Hkn.Module.Notes.Profiles;

public class ProjetProfile : Profile
{
    public ProjetProfile()
    {
        _ = CreateMap<ProjetEntity, Projet>()
            .ReverseMap();
    }
}
