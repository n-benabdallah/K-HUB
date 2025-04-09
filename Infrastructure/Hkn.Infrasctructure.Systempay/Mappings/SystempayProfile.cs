using AutoMapper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Infrasctructure.Systempay.Models;
using Hkn.Module.Transactions.Models;

namespace Hkn.Infrasctructure.Systempay.Mappings;

public class SystempayProfile : Profile
{
    private string? DeviseTrad(string? chaine)
    {
        if (chaine == "EUR")
            return "Euro";

        if (chaine == "Euro")
            return "EUR";

        return null;
    }

    private string? OrderStatusToStatus(string? status)
    {
        if (status == "RUNNING")
            return "Attente";

        if (status == "PAID")
            return "Effectue";

        if (status == "REFUSED")
            return "Attente";

        if (status == "EXPIRED")
            return "Expire";

        if (status == "CANCELLED")
            return "Annule";

        return null;
    }

    public SystempayProfile()
    {
        // Resultat
        _ = CreateMap<PaymentOrder, TransactionCB>()
            .ForMember(e => e.Id, o => o.Ignore())
            .ForMember(e => e.ModuleId, o => o.Ignore())
            .ForMember(e => e.Statut, o => o.MapFrom(n => OrderStatusToStatus(n.PaymentOrderStatus)))
            .ForMember(e => e.Mode, o => o.Ignore())
            .ForMember(e => e.Type, o => o.Ignore())
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Amount))
            .ForMember(e => e.Devise, o => o.MapFrom(n => DeviseTrad(n.Currency)))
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
            .ForMember(e => e.SuppressionUserId, o => o.Ignore())
            .ForMember(e => e.DateExpirationLien, o => o.MapFrom(n => n.ExpirationDate));

        // Requete
        _ = CreateMap<TransactionCB, PaymentOrder>()
            .ForMember(e => e.Amount, o => o.MapFrom(n => n.Montant))
            .ForMember(e => e.Currency, o => o.MapFrom(n => DeviseTrad(n.Devise.ToString())))
            .ForMember(e => e.ChannelDetails, o => o.Ignore())
            .ForMember(e => e.OrderId, o => o.MapFrom(n => n.Id))
            .ForMember(e => e.PaymentOrderId, o => o.MapFrom(n => n.Id))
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
            .ForMember(e => e.Customer, o => o.Ignore())
            .ForMember(e => e.ExpirationDate, o=> o.MapFrom(n => n.DateExpirationLien.DateTime));

        _ = CreateMap<LienSystempayTransaction, PaymentOrder>()
            .ForMember(e => e.PaymentOrderId, o => o.MapFrom(n => n.SystempayId));

        _ = CreateMap<SystempayAnswer, PaymentOrder>();
        _ = CreateMap<SystempayAnswer, SystempayTransaction>();

        _ = CreateMap<SystempayAnswer, TransactionCB>()
            .ForMember(e => e.Id, o => o.Ignore())
            .ForMember(e => e.ModuleId, o => o.Ignore())
            .ForMember(e => e.Statut, o => o.MapFrom(n => OrderStatusToStatus(n.PaymentOrderStatus)))
            .ForMember(e => e.Mode, o => o.Ignore())
            .ForMember(e => e.Type, o => o.Ignore())
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Amount))
            .ForMember(e => e.Devise, o => o.MapFrom(n => DeviseTrad(n.Currency)))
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
            .ForMember(e => e.SuppressionUserId, o => o.Ignore())
            .ForMember(e => e.DateExpirationLien, o => o.MapFrom(n => n.ExpirationDate));
    }
}
