namespace Hkn.Infrasctructure.Systempay.Models;

public class PaymentOrder
{
    // Paramètres principaux
    public int? Amount { get; set; }
    public string? Currency { get; set; }
    public ChannelDetails? ChannelDetails { get; set; }
    public string? OrderId { get; set; }
    public string? PaymentOrderId { get; set; }
    public string? FormAction { get; set; }

    // extensions.Détail de l'ordre de paiement
    public string? CreationDate { get; set; }
    public string? Message { get; set; }
    public string? UpdateDate { get; set; }
    public string? PaymentUrl { get; set; }
    public string? PaymentOrderStatus { get; set; }

    // options générales
    public bool? DataCollectionForm { get; set; }
    public string? ExpirationDate { get; set; }
    public string? Locale { get; set; }
    public string? MerchantComment { get; set; }
    public string? PaymentReceiptEmail { get; set; }
    public int? TaxAmount { get; set; }
    public float? TaxRate { get; set; }
    public string? AllowDFCAmountUpdate { get; set; }
    public object? Metadata { get; set; }
    public string? ReturnMode { get; set; }
    public string? ReturnUrl { get; set; }
    public string? CancelUrl { get; set; }
    public string? SuccessUrl { get; set; }
    public string? RefusedUrl { get; set; }
    public string? ErrorUrl { get; set; }
    public string? PostWalletUrl { get; set; }
    public string? IpnTargetUrl { get; set; }
    public string? RedirectSuccessTimeout { get; set; }
    public string? RedirectErrorTimeout { get; set; }
    public Customer? Customer { get; set; }
}
