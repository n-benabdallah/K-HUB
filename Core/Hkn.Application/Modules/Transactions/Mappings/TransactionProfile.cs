using AutoMapper;
using Hkn.Application.Modules.Transactions.Features.Mandats;
using Hkn.Application.Modules.Transactions.Features.Rib;
using Hkn.Application.Modules.Transactions.Features.Transactions;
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

        _ = CreateMap<CreerTransactionVirementCommand, TransactionVirement>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore());

        _ = CreateMap<CreerTransactionPrelevementCBCommand, TransactionPrelevementCB>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore());

        _ = CreateMap<CreerTransactionPrelevementSepaCommand, TransactionPrelevementSepa>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore());

        _ = CreateMap<CreerAbonnementPremierPaiementCommand, TransactionPrelevementCB>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore());

        _ = CreateMap<CreerMandatCommand, Mandat>()
            .ForMember(e => e.Id, opt => opt.Ignore());

        _ = CreateMap<CreerTransactionRibCommand, TransactionRib>()
            .ForMember(e => e.Id, opt => opt.Ignore());

        _ = CreateMap<CreerAbonnementCommand, Abonnement>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.CBInfosId, opt => opt.Ignore());

        _ = CreateMap<CreerAbonnementPremierPaiementCommand, CreerTransactionPrelevementCBCommand>()
            .ForMember(e => e.Montant, opt => opt.MapFrom(e => e.MontantInitial))
            .ForMember(e => e.AbonnementId, opt => opt.Ignore());

        _ = CreateMap<CreerAbonnementPremierPaiementCommand, CreerAbonnementCommand>();

        _ = CreateMap<CreerAbonnementPaiementRecurrentCommand, RenseignerAbonnementCBInfosCommand>();

        _ = CreateMap<Abonnement, DemarrerAbonnementCommand>();
    }
}
