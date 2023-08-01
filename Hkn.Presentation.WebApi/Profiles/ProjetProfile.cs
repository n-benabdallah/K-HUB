using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Presentation.DTOs;

namespace Hkn.Presentation.WebApi.Profiles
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
