using AutoMapper;
using Hkn.Application.Common.Models.Adresses;
using Hkn.Infrastructure.Gouv.Models.Adresse;

namespace Hkn.Infrastructure.Gouv.Profiles;

public class AdresseProfile : Profile
{
    public AdresseProfile()
    {
        CreateMap<Feature, Adresse>()
            .ForMember(adresse => adresse.Numero, opt => opt.MapFrom(feature => feature.Properties.HouseNumber))
            .ForMember(adresse => adresse.Rue, opt => opt.MapFrom(feature => feature.Properties.Street))
            .ForMember(adresse => adresse.Ville, opt => opt.MapFrom(feature => feature.Properties.City))
            .ForMember(adresse => adresse.CodeVille, opt => opt.MapFrom(feature => feature.Properties.CityCode))
            .ForMember(adresse => adresse.CodePostal, opt => opt.MapFrom(feature => feature.Properties.PostCode));
    }
}
