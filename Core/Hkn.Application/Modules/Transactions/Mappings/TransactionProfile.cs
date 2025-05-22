using AutoMapper;
using Hkn.Application.Modules.Mandats.Features;
using Hkn.Application.Modules.TransactionRibs.Features;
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

        _ = CreateMap<CreerTransactionVirementCommand, TransactionVirement>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore());

        _ = CreateMap<CreerTransactionPrelevementCBCommand, TransactionPrelevementCB>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore());

        _ = CreateMap<CreerTransactionPrelevementSepaCommand, TransactionPrelevementSepa>()
            .ForMember(e => e.Id, opt => opt.Ignore())
            .ForMember(e => e.ModuleId, opt => opt.Ignore());

        _ = CreateMap<CreerMandatCommand, Mandat>()
            .ForMember(e => e.Id, opt => opt.Ignore());

        _ = CreateMap<CreerTransactionRibCommand, TransactionRib>()
            .ForMember(e => e.Id, opt => opt.Ignore());
    }
}
