using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Domain.Temporaries.Projets;

namespace Hkn.Application.Temporaries.Projets.Profiles;

public class ProjetProfile : Profile
{
    public ProjetProfile()
    {
        _ = CreateMap<ProjetEntity, Projet>()
            .ReverseMap();

        _ = CreateMap<ProjetNoteEntity, ProjetNote>()
            .ReverseMap();

        _ = CreateMap<ProjetTacheEntity, ProjetTache>()
            .ReverseMap();
    }
}
