using AutoMapper;
using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Domain.Application.CoucheCompta.Entities;

namespace Hkn.Application.CoucheCompta.Mappings;

public class QuittanceProfile : Profile
{
    public QuittanceProfile()
    {
        _ = CreateMap<CreerQuittanceCommand, Quittance>();
        _ = CreateMap<ValiderQuittanceDansEcheanceCommand, ValiderQuittanceCommand>();

        _ = CreateMap<QuittanceEntity, Quittance>();
        _ = CreateMap<Quittance, QuittanceEntity>();
    }
}
