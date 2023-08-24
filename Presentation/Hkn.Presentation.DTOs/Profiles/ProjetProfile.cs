using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;

namespace Hkn.Presentation.DTOs.Profiles;

public class ProjetProfile : Profile
{
    public ProjetProfile()
    {
        _ = CreateMap<ProjetDTO, Projet>()
            .ForMember(m => m.CreationDate, dto => dto.Ignore())
            .ReverseMap();
    }
}
