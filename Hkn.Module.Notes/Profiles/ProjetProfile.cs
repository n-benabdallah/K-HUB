using AutoMapper;
using Hkn.Domain.Notes;
using Hkn.Domain.Projet;
using Hkn.Module.Notes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Notes.Profiles
{
    public class ProjetProfile : Profile
    {
        public ProjetProfile()
        {
            CreateMap<ProjetEntity, Projet>()
                .ReverseMap();
        }
    }
}
