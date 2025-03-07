using AutoMapper;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;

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
            .ForMember(e => e.DateTransaction, o => o.MapFrom(n => n.DateTransaction))
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.CreationUserId, opt => opt.Ignore())
            .ForMember(e => e.ModificationUserId, opt => opt.Ignore())
            .ForMember(e => e.SuppressionUserId, opt => opt.Ignore()); ;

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
            .ForMember(e => e.DateTransaction, o => o.MapFrom(n => n.DateTransaction))
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.CreationDate, opt => opt.Ignore())
            .ForMember(e => e.ModificationDate, opt => opt.Ignore())
            .ForMember(e => e.SuppressionDate, opt => opt.Ignore())
            .ForMember(e => e.EstSupprime, opt => opt.Ignore())
            .ForMember(e => e.SuppressionToken, opt => opt.Ignore())
            .ForMember(e => e.CreationUserId, opt => opt.Ignore())
            .ForMember(e => e.ModificationUserId, opt => opt.Ignore())
            .ForMember(e => e.SuppressionUserId, opt => opt.Ignore());
    }
}
