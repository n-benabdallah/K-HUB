using AutoMapper;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Models;

namespace Hkn.Module.Transactions.Mappings;

class TransactionProfile : Profile
{
    public TransactionProfile() 
    {
        _ = CreateMap<TransactionEntity, Transaction>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ApplicationId))
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Mode, o => o.MapFrom(n => n.Mode))
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.Devise, o => o.MapFrom(n => n.Devise))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.HokenRibId, o => o.MapFrom(n => n.HokenRibId))
            .ForMember(e => e.TransactionDate, o => o.MapFrom(n => n.TransactionDate))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId));

        _ = CreateMap<Transaction, TransactionEntity>()
            .ForMember(e => e.ApplicationId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ModuleId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Mode, o => o.MapFrom(n => n.Mode))
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.Devise, o => o.MapFrom(n => n.Devise))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.HokenRibId, o => o.MapFrom(n => n.HokenRibId))
            .ForMember(e => e.TransactionDate, o => o.MapFrom(n => n.TransactionDate))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId));

        _ = CreateMap<TransactionCBEntity, TransactionCB>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ApplicationId))
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Mode, o => o.MapFrom(n => n.Mode))
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.Devise, o => o.MapFrom(n => n.Devise))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.HokenRibId, o => o.MapFrom(n => n.HokenRibId))
            .ForMember(e => e.TransactionDate, o => o.MapFrom(n => n.TransactionDate))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId))
            .ForMember(e => e.ExpirationLienDate, o => o.MapFrom(n => n.ExpirationLienDate));

        _ = CreateMap<TransactionCB, TransactionCBEntity>()
            .ForMember(e => e.ApplicationId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ModuleId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Mode, o => o.MapFrom(n => n.Mode))
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.Devise, o => o.MapFrom(n => n.Devise))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.HokenRibId, o => o.MapFrom(n => n.HokenRibId))
            .ForMember(e => e.TransactionDate, o => o.MapFrom(n => n.TransactionDate))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId))
            .ForMember(e => e.ExpirationLienDate, o => o.MapFrom(n => n.ExpirationLienDate));

        _ = CreateMap<LienSystempayTransaction, LienSystempayTransactionEntity>()
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.ModuleId))
            .ForMember(e => e.SystempayId, o => o.MapFrom(n => n.SystempayId))
            .ForMember(e => e.UrlTransaction, o => o.MapFrom(n => n.UrlTransaction));

        _ = CreateMap<LienSystempayTransactionEntity, LienSystempayTransaction>()
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.ModuleId))
            .ForMember(e => e.SystempayId, o => o.MapFrom(n => n.SystempayId))
            .ForMember(e => e.UrlTransaction, o => o.MapFrom(n => n.UrlTransaction));

        _ = CreateMap<TransactionVirementEntity, TransactionVirement>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ApplicationId))
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Mode, o => o.MapFrom(n => n.Mode))
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.Devise, o => o.MapFrom(n => n.Devise))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.HokenRibId, o => o.MapFrom(n => n.HokenRibId))
            .ForMember(e => e.TransactionDate, o => o.MapFrom(n => n.TransactionDate))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId))
            .ForMember(e => e.ClientRibId, o => o.MapFrom(n => n.ClientRibId))
            .ForMember(e => e.TransfertDate, o => o.MapFrom(n => n.TransfertDate))
            .ForMember(e => e.VirementDate, o => o.MapFrom(n => n.VirementDate));

        _ = CreateMap<TransactionVirement, TransactionVirementEntity>()
            .ForMember(e => e.ApplicationId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ModuleId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Mode, o => o.MapFrom(n => n.Mode))
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.Devise, o => o.MapFrom(n => n.Devise))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.HokenRibId, o => o.MapFrom(n => n.HokenRibId))
            .ForMember(e => e.TransactionDate, o => o.MapFrom(n => n.TransactionDate))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId))
            .ForMember(e => e.ClientRibId, o => o.MapFrom(n => n.ClientRibId))
            .ForMember(e => e.TransfertDate, o => o.MapFrom(n => n.TransfertDate))
            .ForMember(e => e.VirementDate, o => o.MapFrom(n => n.VirementDate));

        _ = CreateMap<TransactionPrelevementCBEntity, TransactionPrelevementCB>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ApplicationId))
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Mode, o => o.MapFrom(n => n.Mode))
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.Devise, o => o.MapFrom(n => n.Devise))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.HokenRibId, o => o.MapFrom(n => n.HokenRibId))
            .ForMember(e => e.TransactionDate, o => o.MapFrom(n => n.TransactionDate))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId))
            .ForMember(e => e.PrelevementDate, o => o.MapFrom(n => n.PrelevementDate));

        _ = CreateMap<TransactionPrelevementCB, TransactionPrelevementCBEntity>()
            .ForMember(e => e.ApplicationId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ModuleId))
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut))
            .ForMember(e => e.Type, o => o.MapFrom(n => n.Type))
            .ForMember(e => e.Mode, o => o.MapFrom(n => n.Mode))
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.Devise, o => o.MapFrom(n => n.Devise))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.HokenRibId, o => o.MapFrom(n => n.HokenRibId))
            .ForMember(e => e.TransactionDate, o => o.MapFrom(n => n.TransactionDate))
            .ForMember(e => e.CreationDate, o => o.MapFrom(n => n.CreationDate))
            .ForMember(e => e.ModificationDate, o => o.MapFrom(n => n.ModificationDate))
            .ForMember(e => e.SuppressionDate, o => o.MapFrom(n => n.SuppressionDate))
            .ForMember(e => e.EstSupprime, o => o.MapFrom(n => n.EstSupprime))
            .ForMember(e => e.SuppressionToken, o => o.MapFrom(n => n.SuppressionToken))
            .ForMember(e => e.CreationUserId, o => o.MapFrom(n => n.CreationUserId))
            .ForMember(e => e.ModificationUserId, o => o.MapFrom(n => n.ModificationUserId))
            .ForMember(e => e.SuppressionUserId, o => o.MapFrom(n => n.SuppressionUserId))
            .ForMember(e => e.PrelevementDate, o => o.MapFrom(n => n.PrelevementDate));

        _ = CreateMap<TransactionPrelevementSepa, TransactionPrelevementSepaEntity>()
            .ForMember(e => e.ApplicationId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ModuleId));
        _ = CreateMap<TransactionPrelevementSepaEntity, TransactionPrelevementSepa>()
            .ForMember(e => e.Id, o => o.MapFrom(n => n.ApplicationId))
            .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.Id));

        _ = CreateMap<LotPrelevements, LotPrelevementsEntity>();
        _ = CreateMap<LotPrelevementsEntity, LotPrelevements>();

        _ = CreateMap<Mandat, MandatEntity>();
        _ = CreateMap<MandatEntity, Mandat>();

        _ = CreateMap<TransactionRib, TransactionRibEntity>();
        _ = CreateMap<TransactionRibEntity, TransactionRib>();
    }
}
