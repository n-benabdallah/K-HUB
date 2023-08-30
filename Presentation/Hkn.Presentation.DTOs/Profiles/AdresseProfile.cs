using AutoMapper;
using Hkn.Application.Common.Models.Adresses;

namespace Hkn.Presentation.DTOs.Profiles
{
    public class AdresseProfile : Profile
    {
        public AdresseProfile()
        {
            CreateMap<Adresse, AdresseDTO>()
                .ReverseMap();
        }
    }
}
