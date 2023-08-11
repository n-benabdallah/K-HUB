using AutoMapper;
using Hkn.Application.Modules.Taches.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Presentation.DTOs.Profiles
{
    public class TacheProfile : Profile
    {
        public TacheProfile()
        {
            CreateMap<TacheDTO, Tache>()
                .ForMember(m => m.CreatedAt, dto => dto.Ignore())
                .ForMember(m => m.CreatedBy, dto => dto.Ignore())
                .ForMember(m => m.CreatedById, dto => dto.Ignore())
                .ReverseMap();
        }
    }
}
