using AutoMapper;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Infrasctructure.Systempay.Models;

namespace Hkn.Infrasctructure.Systempay.Mappings;

public class SystempayProfile : Profile
{
    public SystempayProfile()
    {
        // Resultat
        _ = CreateMap<PaymentOrder, Transaction>()
            .ForMember(e => e.Id, o => o.Ignore())
            .ForMember(e => e.ModuleId, o => o.Ignore())
            .ForMember(e => e.Statut, o => o.MapFrom(n => n.PaymentOrderStatus))
            .ForMember(e => e.Type, o => o.Ignore())
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Amount))
            .ForMember(e => e.Devise, o => o.MapFrom(n => n.Currency))
            .ForMember(e => e.Libelle, o => o.MapFrom(n => n.Message))
            .ForMember(e => e.HokenRibId, o => o.Ignore())
            .ForMember(e => e.DateTransaction, o => o.Ignore())
            .ForMember(e => e.CreationDate, o => o.Ignore())
            .ForMember(e => e.ModificationDate, o => o.Ignore())
            .ForMember(e => e.SuppressionDate, o => o.Ignore())
            .ForMember(e => e.EstSupprime, o => o.Ignore())
            .ForMember(e => e.SuppressionToken, o => o.Ignore())
            .ForMember(e => e.CreationUserId, o => o.Ignore())
            .ForMember(e => e.ModificationUserId, o => o.Ignore())
            .ForMember(e => e.SuppressionUserId, o => o.Ignore());

        // Requete
        _ = CreateMap<Transaction, PaymentOrder>()
            .ForMember(e => e.Amount, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.Currency, o => o.MapFrom(n => n.Devise))
            .ForMember(e => e.ChannelDetails, o => o.Ignore())
            .ForMember(e => e.OrderId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.PaymentOrderId, o => o.Ignore())
            .ForMember(e => e.FormAction, o => o.Ignore())
            .ForMember(e => e.CreationDate, o => o.Ignore())
            .ForMember(e => e.Message, o => o.MapFrom(n => n.Libelle))
            .ForMember(e => e.UpdateDate, o => o.Ignore())
            .ForMember(e => e.PaymentUrl, o => o.Ignore())
            .ForMember(e => e.PaymentOrderStatus, o => o.Ignore())
            .ForMember(e => e.DataCollectionForm, o => o.Ignore())
            .ForMember(e => e.ExpirationDate, o => o.Ignore())
            .ForMember(e => e.Locale, o => o.Ignore())
            .ForMember(e => e.MerchantComment, o => o.Ignore())
            .ForMember(e => e.PaymentReceiptEmail, o => o.Ignore())
            .ForMember(e => e.TaxAmount, o => o.Ignore())
            .ForMember(e => e.TaxRate, o => o.Ignore())
            .ForMember(e => e.AllowDFCAmountUpdate, o => o.Ignore())
            .ForMember(e => e.Metadata, o => o.Ignore())
            .ForMember(e => e.ReturnMode, o => o.Ignore())
            .ForMember(e => e.ReturnUrl, o => o.Ignore())
            .ForMember(e => e.CancelUrl, o => o.Ignore())
            .ForMember(e => e.SuccessUrl, o => o.Ignore())
            .ForMember(e => e.RefusedUrl, o => o.Ignore())
            .ForMember(e => e.ErrorUrl, o => o.Ignore())
            .ForMember(e => e.PostWalletUrl, o => o.Ignore())
            .ForMember(e => e.IpnTargetUrl, o => o.Ignore())
            .ForMember(e => e.RedirectSuccessTimeout, o => o.Ignore())
            .ForMember(e => e.RedirectErrorTimeout, o => o.Ignore())
            .ForMember(e => e.Customer, o => o.Ignore());
    }
}
