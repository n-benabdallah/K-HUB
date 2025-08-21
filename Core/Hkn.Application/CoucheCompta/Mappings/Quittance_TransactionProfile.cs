using AutoMapper;
using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Domain.Application.CoucheCompta.Entities;

namespace Hkn.Application.CoucheCompta.Mappings;

public class Quittance_TransactionProfile : Profile
{
    public Quittance_TransactionProfile()
    {
        _ = CreateMap<CreerQuittance_TransactionCommand, Quittance_Transaction>();

        _ = CreateMap<QuittanceEntity_TransactionEntity, Quittance_Transaction>()
            .ForMember(e => e.QuittanceId, o => o.MapFrom(n => n.QuittanceId))
            .ForMember(e => e.TransactionId, o => o.MapFrom(n => n.TransactionId));

        _ = CreateMap<Quittance_Transaction, QuittanceEntity_TransactionEntity>()
            .ForMember(e => e.QuittanceId, o => o.MapFrom(n => n.QuittanceId))
            .ForMember(e => e.TransactionId, o => o.MapFrom(n => n.TransactionId));
    }
}