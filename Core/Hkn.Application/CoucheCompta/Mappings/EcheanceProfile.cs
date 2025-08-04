using AutoMapper;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Domain.Application.CoucheCompta.Entities;

namespace Hkn.Application.CoucheCompta.Mappings;

public class EcheanceProfile : Profile
{
    public EcheanceProfile()
    {
        _ = CreateMap<EcheanceEntity, Echeance>();
        _ = CreateMap<Echeance, EcheanceEntity>();
    }
}
