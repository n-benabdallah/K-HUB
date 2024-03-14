using AutoMapper;
using Hkn.Application.Application.LiaisonsTaches.Models;
using Hkn.Domain.Application.LiaisonsTaches.Entities;

namespace Hkn.Application.Application.LiaisonsTaches.Mappings;
public class LiaisonTacheProfile : Profile
{
    public LiaisonTacheProfile()
    {
        _ = CreateMap<LiaisonTacheEntity, LiaisonTache>()
            .ReverseMap();
    }
}
