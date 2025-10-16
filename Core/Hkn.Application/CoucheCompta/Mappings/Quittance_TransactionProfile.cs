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
        _ = CreateMap<LierTransactionQuittanceCommand, CreerQuittance_TransactionCommand>();

        _ = CreateMap<QuittanceEntity_TransactionEntity, Quittance_Transaction>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.QuittanceId, o => o.MapFrom(n => n.QuittanceId))
            .ForMember(e => e.TransactionId, o => o.MapFrom(n => n.TransactionId))
            .ForMember(e => e.DossierId, o => o.MapFrom(n => n.DossierId))
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.AffectationDate, o => o.MapFrom(n => n.AffectationDate));

        _ = CreateMap<Quittance_Transaction, QuittanceEntity_TransactionEntity>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.QuittanceId, o => o.MapFrom(n => n.QuittanceId))
            .ForMember(e => e.TransactionId, o => o.MapFrom(n => n.TransactionId))
            .ForMember(e => e.DossierId, o => o.MapFrom(n => n.DossierId))
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.AffectationDate, o => o.MapFrom(n => n.AffectationDate))
            .ForMember(e => e.Quittance, o => o.Ignore())
            .ForMember(e => e.Transaction, o => o.Ignore());
    }
}