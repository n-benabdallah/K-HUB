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
        _ = CreateMap<CreerQuittanceAssuranceCommand, QuittanceAssurance>();
        _ = CreateMap<ValiderQuittanceDansEcheanceCommand, ValiderQuittanceCommand>();

        _ = CreateMap<QuittanceEntity, Quittance>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.ContratId, o => o.MapFrom(n => n.ContratId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.StatutDate, o => o.MapFrom(n => n.StatutDate))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Nature, o => o.MapFrom(n => n.Nature))
            .ForMember(e => e.ClientSommeTTC, o => o.MapFrom(n => n.ClientSommeTTC))
            .ForMember(e => e.EcheanceId, o => o.MapFrom(n => n.EcheanceId))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken));

        _ = CreateMap<Quittance, QuittanceEntity>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.ContratId, o => o.MapFrom(n => n.ContratId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.StatutDate, o => o.MapFrom(n => n.StatutDate))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Nature, o => o.MapFrom(n => n.Nature))
            .ForMember(e => e.ClientSommeTTC, o => o.MapFrom(n => n.ClientSommeTTC))
            .ForMember(e => e.EcheanceId, o => o.MapFrom(n => n.EcheanceId))
            .ForMember(e => e.Echeance, o => o.Ignore())
            .ForMember(e => e.LiensTransactions, o => o.Ignore())
            .ForMember(e => e.CreationDate, o => o.Ignore())
            .ForMember(e => e.ModificationDate, o => o.Ignore())
            .ForMember(e => e.SuppressionDate, o => o.Ignore())
            .ForMember(e => e.EstSupprime, o => o.Ignore())
            .ForMember(e => e.SuppressionToken, o => o.Ignore());

        _ = CreateMap<QuittanceAssuranceEntity, QuittanceAssurance>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.ContratId, o => o.MapFrom(n => n.ContratId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.StatutDate, o => o.MapFrom(n => n.StatutDate))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Nature, o => o.MapFrom(n => n.Nature))
            .ForMember(e => e.ClientSommeTTC, o => o.MapFrom(n => n.ClientSommeTTC))
            .ForMember(e => e.EcheanceId, o => o.MapFrom(n => n.EcheanceId))
            .ForMember(e => e.CompagnieHT, o => o.MapFrom(n => n.CompagnieHT))
            .ForMember(e => e.CompagnieTTC, o => o.MapFrom(n => n.CompagnieTTC))
            .ForMember(e => e.HokenCommission, o => o.MapFrom(n => n.HokenCommission))
            .ForMember(e => e.CourtierHonoraires, o => o.MapFrom(n => n.CourtierHonoraires))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken));

        _ = CreateMap<QuittanceAssurance, QuittanceAssuranceEntity>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.ContratId, o => o.MapFrom(n => n.ContratId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.StatutDate, o => o.MapFrom(n => n.StatutDate))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Nature, o => o.MapFrom(n => n.Nature))
            .ForMember(e => e.ClientSommeTTC, o => o.MapFrom(n => n.ClientSommeTTC))
            .ForMember(e => e.EcheanceId, o => o.MapFrom(n => n.EcheanceId))
            .ForMember(e => e.CompagnieHT, o => o.MapFrom(n => n.CompagnieHT))
            .ForMember(e => e.CompagnieTTC, o => o.MapFrom(n => n.CompagnieTTC))
            .ForMember(e => e.HokenCommission, o => o.MapFrom(n => n.HokenCommission))
            .ForMember(e => e.CourtierHonoraires, o => o.MapFrom(n => n.CourtierHonoraires))
            .ForMember(e => e.Echeance, o => o.Ignore())
            .ForMember(e => e.LiensTransactions, o => o.Ignore())
            .ForMember(e => e.CreationDate, o => o.Ignore())
            .ForMember(e => e.ModificationDate, o => o.Ignore())
            .ForMember(e => e.SuppressionDate, o => o.Ignore())
            .ForMember(e => e.EstSupprime, o => o.Ignore())
            .ForMember(e => e.SuppressionToken, o => o.Ignore());
    }
}
