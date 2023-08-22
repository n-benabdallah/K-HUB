using AutoMapper;
using Hkn.Application.Common.Models.Adresses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
