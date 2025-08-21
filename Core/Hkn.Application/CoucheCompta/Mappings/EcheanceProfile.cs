using AutoMapper;
using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Domain.Application.CoucheCompta.Entities;

namespace Hkn.Application.CoucheCompta.Mappings;

public class EcheanceProfile : Profile
{
    public EcheanceProfile()
    {
        _ = CreateMap<CreerEcheanceCommand, Echeance>();

        _ = CreateMap<EcheanceEntity, Echeance>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.DossierId, o => o.MapFrom(n => n.DossierId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.StatutDate, o => o.MapFrom(n => n.StatutDate))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Nature, o => o.MapFrom(n => n.Nature))
            .ForMember(e => e.MontantTotal, o => o.MapFrom(n => n.MontantTotal))
            .ForMember(e => e.RestantDu, o => o.MapFrom(n => n.RestantDu))
            .ForMember(e => e.DebutDate, o => o.MapFrom(n => n.DebutDate))
            .ForMember(e => e.FinDate, o => o.MapFrom(n => n.FinDate))
            .ForMember(e => e.MEDDate, o => o.MapFrom(n => n.MEDDate))
            .ForMember(e => e.SUSPDate, o => o.MapFrom(n => n.SUSPDate))
            .ForMember(e => e.RNPPDate, o => o.MapFrom(n => n.RNPPDate))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken));

        _ = CreateMap<Echeance, EcheanceEntity>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.DossierId, o => o.MapFrom(n => n.DossierId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.StatutDate, o => o.MapFrom(n => n.StatutDate))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Nature, o => o.MapFrom(n => n.Nature))
            .ForMember(e => e.MontantTotal, o => o.MapFrom(n => n.MontantTotal))
            .ForMember(e => e.RestantDu, o => o.MapFrom(n => n.RestantDu))
            .ForMember(e => e.DebutDate, o => o.MapFrom(n => n.DebutDate))
            .ForMember(e => e.FinDate, o => o.MapFrom(n => n.FinDate))
            .ForMember(e => e.MEDDate, o => o.MapFrom(n => n.MEDDate))
            .ForMember(e => e.SUSPDate, o => o.MapFrom(n => n.SUSPDate))
            .ForMember(e => e.RNPPDate, o => o.MapFrom(n => n.RNPPDate))
            .ForMember(e => e.Quittances, o => o.Ignore())
            .ForMember(e => e.CreationDate, o => o.Ignore())
            .ForMember(e => e.ModificationDate, o => o.Ignore())
            .ForMember(e => e.SuppressionDate, o => o.Ignore())
            .ForMember(e => e.EstSupprime, o => o.Ignore())
            .ForMember(e => e.SuppressionToken, o => o.Ignore());
    }
}