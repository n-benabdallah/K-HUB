using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Domain.Projet;

namespace Hkn.Module.Notes.Profiles;

public class ProjetProfile : Profile
{
    public ProjetProfile()
    {
        CreateMap<ProjetEntity, Projet>()
            .ReverseMap();
    }
}
