using AutoMapper;
using Hkn.Application.Modules.Transactions.Features;
using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Mappings;

public class TransactionProfile : Profile
{
    public TransactionProfile()
    {
        _ = CreateMap<CreerTransactionCommand, Transaction>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore());

        _ = CreateMap<CreerTransactionCBCommand, TransactionCB>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore());

        _ = CreateMap<TransactionCB, TransactionCB>()
            .ForMember(e => e.Id, o => o.Ignore())
            .ForMember(e => e.ModuleId, o => o.Ignore())
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.Statut)) 
            .ForMember(e => e.Mode, o => o.Ignore()) 
            .ForMember(e => e.Type, o => o.Ignore())
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Montant)) // TODO : est-ce qu'on veut ça ?
            .ForMember(e => e.Devise, o => o.MapFrom(n => n.Devise))// TODO : est-ce qu'on veut ça ?
            .ForMember(e => e.Libelle, o => o.Ignore())
            .ForMember(e => e.HokenRibId, o => o.Ignore())
            .ForMember(e => e.DateTransaction, o => o.Ignore())
            .ForMember(e => e.CreationDate, o => o.Ignore())
            .ForMember(e => e.ModificationDate, o => o.Ignore())
            .ForMember(e => e.SuppressionDate, o => o.Ignore())
            .ForMember(e => e.EstSupprime, o => o.Ignore())
            .ForMember(e => e.SuppressionToken, o => o.Ignore())
            .ForMember(e => e.CreationUserId, o => o.Ignore())
            .ForMember(e => e.ModificationUserId, o => o.Ignore())
            .ForMember(e => e.SuppressionUserId, o => o.Ignore())
            .ForMember(e => e.DateExpirationLien, o => o.MapFrom(n => n.DateExpirationLien)); // TODO : est-ce qu'on veut ça ?

    }
}
