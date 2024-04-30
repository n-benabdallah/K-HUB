using AutoMapper;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;

namespace Hkn.Application.CoucheCourtiers.Agences.Mappings;
public class AgenceProfile : Profile
{
    public AgenceProfile()
    {
        _ = CreateMap<Agence, AgenceEntity>()
            .ForMember(e => e.Id, opt => opt.Ignore());
    }
}
