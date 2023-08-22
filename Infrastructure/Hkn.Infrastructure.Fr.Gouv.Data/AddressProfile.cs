using AutoMapper;
using Hkn.Application.Common.Models.Adresses;
using Hkn.Infrastructure.Fr.Gouv.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Fr.Gouv.Data;

public class AddressProfile : Profile
{
    public AddressProfile()
    {
        CreateMap<Feature, Adresse>()
            .ForMember(adresse => adresse.Numero, opt => opt.MapFrom(feature => feature.Properties.HouseNumber))
            .ForMember(adresse => adresse.Rue, opt => opt.MapFrom(feature => feature.Properties.Street))
            .ForMember(adresse => adresse.Ville, opt => opt.MapFrom(feature => feature.Properties.City))
            .ForMember(adresse => adresse.CodeVille, opt => opt.MapFrom(feature => feature.Properties.CityCode))
            .ForMember(adresse => adresse.CodePostal, opt => opt.MapFrom(feature => feature.Properties.PostCode));
    }
}
