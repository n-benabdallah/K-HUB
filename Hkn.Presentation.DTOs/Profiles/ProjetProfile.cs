using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;

namespace Hkn.Presentation.DTOs.Profiles
{
    public class ProjetProfile : Profile
    {
        public ProjetProfile()
        {
            CreateMap<ProjetDTO, Projet>()
                .ForMember(m => m.CreatedAt, dto => dto.Ignore())
                .ReverseMap();
        }
    }
}
