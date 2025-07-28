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

    private bool? CBStatusToBool(string? status)
    {
        if (status == "ACTIVE")
            return true;
        else // EXPIRED / CANCELLED / ALL
            return false;
    }

    private DateTimeOffset? CBInfosToDateExpiration(string? mois, string? annee)
    {
        if (int.TryParse(annee, out int y) && int.TryParse(mois, out int m))
        {
            try
            {
                DateTimeOffset date = new (y, m, 1, 0, 0, 0, TimeSpan.Zero);
                return date;
            }
            catch (ArgumentOutOfRangeException)
            {
                // Au cas où mois ou année sont hors bornes (ex: mois = 13)
                return null;
            }
        }
        
        return null;
    }

    public SystempayProfile()
    {
        _ = CreateMap<PaymentOrder, TransactionCB>()
            .ForMember(e => e.Id, o => o.Ignore())
            .ForMember(e => e.ModuleId, o => o.Ignore())
            .ForMember(e => e.Statut, o => o.MapFrom(n => OrderStatusToStatus(n.PaymentOrderStatus)))
            .ForMember(e => e.Mode, o => o.Ignore())
            .ForMember(e => e.Type, o => o.Ignore())
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Amount / 100))
            .ForMember(e => e.Devise, o => o.MapFrom(n => DeviseTrad(n.Currency)))
            .ForMember(e => e.Libelle, o => o.Ignore())
            .ForMember(e => e.HokenRibId, o => o.Ignore())
            .ForMember(e => e.TransactionDate, o => o.Ignore())
            .ForMember(e => e.CreationDate, o => o.Ignore())
            .ForMember(e => e.ModificationDate, o => o.Ignore())
            .ForMember(e => e.SuppressionDate, o => o.Ignore())
            .ForMember(e => e.EstSupprime, o => o.Ignore())
            .ForMember(e => e.SuppressionToken, o => o.Ignore())
            .ForMember(e => e.CreationUserId, o => o.Ignore())
            .ForMember(e => e.ModificationUserId, o => o.Ignore())
            .ForMember(e => e.SuppressionUserId, o => o.Ignore())
            .ForMember(e => e.ExpirationLienDate, o => o.MapFrom(n => n.ExpirationDate));

        _ = CreateMap<TransactionCB, PaymentOrder>()
            .ForMember(e => e.Amount, o => o.MapFrom(n => n.Montant * 100))
            .ForMember(e => e.Currency, o => o.MapFrom(n => DeviseTrad(n.Devise.ToString())))
            .ForMember(e => e.ChannelDetails, o => o.Ignore())
            .ForMember(e => e.OrderId, o => o.MapFrom(n => n.ModuleId))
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
            .ForMember(e => e.Customer, o => o.Ignore())
            .ForMember(e => e.ExpirationDate, o => o.MapFrom(n => n.ExpirationLienDate.DateTime));

        _ = CreateMap<PaymentOrder, TransactionPrelevementCB>()
            .ForMember(e => e.Id, o => o.Ignore())
            .ForMember(e => e.ModuleId, o => o.Ignore())
            .ForMember(e => e.Statut, o => o.MapFrom(n => OrderStatusToStatus(n.PaymentOrderStatus)))
            .ForMember(e => e.Mode, o => o.Ignore())
            .ForMember(e => e.Type, o => o.Ignore())
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Amount / 100))
            .ForMember(e => e.Devise, o => o.MapFrom(n => DeviseTrad(n.Currency)))
            .ForMember(e => e.Libelle, o => o.Ignore())
            .ForMember(e => e.HokenRibId, o => o.Ignore())
            .ForMember(e => e.TransactionDate, o => o.Ignore())
            .ForMember(e => e.MetaData, o => o.MapFrom(n => n.Message))
            .ForMember(e => e.CreationDate, o => o.Ignore())
            .ForMember(e => e.ModificationDate, o => o.Ignore())
            .ForMember(e => e.SuppressionDate, o => o.Ignore())
            .ForMember(e => e.EstSupprime, o => o.Ignore())
            .ForMember(e => e.SuppressionToken, o => o.Ignore())
            .ForMember(e => e.CreationUserId, o => o.Ignore())
            .ForMember(e => e.ModificationUserId, o => o.Ignore())
            .ForMember(e => e.SuppressionUserId, o => o.Ignore())
            .ForMember(e => e.PrelevementDate, o => o.Ignore())
            .ForMember(e => e.AbonnementId, o => o.Ignore());

        _ = CreateMap<TransactionPrelevementCB, PaymentOrder>()
            .ForMember(e => e.Amount, o => o.MapFrom(n => n.Montant * 100))
            .ForMember(e => e.Currency, o => o.MapFrom(n => DeviseTrad(n.Devise.ToString())))
            .ForMember(e => e.ChannelDetails, o => o.Ignore())
            .ForMember(e => e.OrderId, o => o.MapFrom(n => n.ModuleId))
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
            .ForMember(e => e.Customer, o => o.Ignore())
            .ForMember(e => e.ExpirationDate, o => o.Ignore());

        _ = CreateMap<LienSystempayTransactionCB, PaymentOrder>()
            .ForMember(e => e.PaymentOrderId, o => o.MapFrom(n => n.SystempayId));

        _ = CreateMap<LienSystempayTransactionPrelevementCB, PaymentOrder>()
            .ForMember(e => e.PaymentOrderId, o => o.MapFrom(n => n.SystempayId));

        _ = CreateMap<LienSystempayAbonnement, Subscription>()
            .ForMember(e => e.SubscriptionId, o => o.MapFrom(n => n.SystempayId))
            .ForMember(e => e.PaymentMethodToken, o => o.MapFrom(n => n.Alias))
            .ForMember(e => e.OrderId, o => o.MapFrom(n => n.ModuleId));

        _ = CreateMap<SystempayAnswer, TransactionCB>()
            .ForMember(e => e.Id, o => o.Ignore())
            .ForMember(e => e.ModuleId, o => o.Ignore())
            .ForMember(e => e.Statut, o => o.MapFrom(n => OrderStatusToStatus(n.PaymentOrderStatus)))
            .ForMember(e => e.Mode, o => o.Ignore())
            .ForMember(e => e.Type, o => o.Ignore())
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Amount / 100))
            .ForMember(e => e.Devise, o => o.MapFrom(n => DeviseTrad(n.Currency)))
            .ForMember(e => e.Libelle, o => o.Ignore())
            .ForMember(e => e.HokenRibId, o => o.Ignore())
            .ForMember(e => e.TransactionDate, o => o.Ignore())
            .ForMember(e => e.MetaData, o => o.MapFrom(n => n.Message))
            .ForMember(e => e.CreationDate, o => o.Ignore())
            .ForMember(e => e.ModificationDate, o => o.Ignore())
            .ForMember(e => e.SuppressionDate, o => o.Ignore())
            .ForMember(e => e.EstSupprime, o => o.Ignore())
            .ForMember(e => e.SuppressionToken, o => o.Ignore())
            .ForMember(e => e.CreationUserId, o => o.Ignore())
            .ForMember(e => e.ModificationUserId, o => o.Ignore())
            .ForMember(e => e.SuppressionUserId, o => o.Ignore())
            .ForMember(e => e.ExpirationLienDate, o => o.MapFrom(n => n.ExpirationDate));

        _ = CreateMap<SystempayAnswer, TransactionPrelevementCB>()
            .ForMember(e => e.Id, o => o.Ignore())
            .ForMember(e => e.ModuleId, o => o.Ignore())
            .ForMember(e => e.Statut, o => o.MapFrom(n => OrderStatusToStatus(n.PaymentOrderStatus)))
            .ForMember(e => e.Mode, o => o.Ignore())
            .ForMember(e => e.Type, o => o.Ignore())
            .ForMember(e => e.Montant, o => o.MapFrom(n => n.Amount / 100))
            .ForMember(e => e.Devise, o => o.MapFrom(n => DeviseTrad(n.Currency)))
            .ForMember(e => e.Libelle, o => o.Ignore())
            .ForMember(e => e.HokenRibId, o => o.Ignore())
            .ForMember(e => e.TransactionDate, o => o.Ignore())
            .ForMember(e => e.MetaData, o => o.MapFrom(n => n.Message))
            .ForMember(e => e.CreationDate, o => o.Ignore())
            .ForMember(e => e.ModificationDate, o => o.Ignore())
            .ForMember(e => e.SuppressionDate, o => o.Ignore())
            .ForMember(e => e.EstSupprime, o => o.Ignore())
            .ForMember(e => e.SuppressionToken, o => o.Ignore())
            .ForMember(e => e.CreationUserId, o => o.Ignore())
            .ForMember(e => e.ModificationUserId, o => o.Ignore())
            .ForMember(e => e.SuppressionUserId, o => o.Ignore())
            .ForMember(e => e.PrelevementDate, o => o.Ignore())
            .ForMember(e => e.AbonnementId, o => o.Ignore());

        _ = CreateMap<SystempayAnswer, CBInfos>()
            .ForMember(e => e.Id, o => o.Ignore())
            .ForMember(e => e.Alias, o => o.MapFrom(n => n.PaymentMethodToken))
            .ForMember(e => e.Pan, o => o.MapFrom(n => n.TokenDetails == null ? null : n.TokenDetails.Pan))
            .ForMember(e => e.DebutDate, o => o.MapFrom(n => DateTimeOffset.Now))
            .ForMember(e => e.FinDate, o => o.MapFrom(n => n.TokenDetails == null ? null :  CBInfosToDateExpiration(n.TokenDetails.ExpiryMonth, n.TokenDetails.ExpiryYear)))
            .ForMember(e => e.EstActif, o => o.MapFrom(n => CBStatusToBool(n.Status)));

        _ = CreateMap<SystempayAnswer, Abonnement>()
            .ForMember(e => e.Id, o => o.Ignore())
            .ForMember(e => e.MontantInitial, o => o.Ignore())
            .ForMember(e => e.MontantRecurrent, o => o.MapFrom(n => n.Amount / 100))
            .ForMember(e => e.DebutDate, o => o.Ignore())
            .ForMember(e => e.FinDate, o => o.Ignore())
            .ForMember(e => e.Frequence, o => o.Ignore())
            .ForMember(e => e.PrelevementJour, o => o.Ignore())
            .ForMember(e => e.CBInfosId, o => o.Ignore())
            .ForMember(e => e.EstActif, o => o.Ignore());

        _ = CreateMap<SystempayAnswer, PaymentOrder>();

        _ = CreateMap<SystempayAnswer, SystempayTransaction>();
    }
}
