namespace Hkn.Infrasctructure.Systempay.Models;

public class SystempayAnswer
{
    public string? PaymentOrderId { get; set; } // SystempayId: Référence unique de l'ordre de paiement générée par la plateforme. 
    public string? PaymentUrl { get; set; } // URL à appeler pour afficher l'ordre de paiement
    public string? PaymentOrderStatus { get; set; } // Statut de l'ordre de paiement. (RUNNING/PAID/REFUSED/EXPIRED/CANCELLED)
    public DateTime? CreationDate { get; set; } // Date et heure de creation de l'ordre de paiement.
    public DateTime? UpdateDate { get; set; } // 
    public int? Amount { get; set; } // Montant du paiement dans sa plus petite unité monétaire
    public string? Currency { get; set; } // Devise du paiement
    public string? Locale { get; set; } // Permet de définir la langue des pages de paiement et de l'e-mail de confirmation
    public string? StrongAuthentification { get; set; } //
    public string? OrderId { get; set; } //AppId : Référence de la commande définie par le marchand.
    public ChannelDetails? ChannelDetails { get; set; }
    public string? PaimentReceiptEmail { get; set; } // 
    public string? TaxRate { get; set; } // 
    public int? TaxAmount { get; set; } // 
    public DateTime? ExpirationDate { get; set; } // Date et heure d'expiration de l'ordre de paiement, au format ISO-8601.
    public bool? DataCollectionForm { get; set; } // Utilisation du formulaire de collecte de données. Si défini à true, le formulaire de collecte de données sera affiché avant le formulaire de paiement.
    public string? AllowDFCAmountUpdate { get; set; } // permet de définir si la modification du montant est possible dans le formulaire de collecte de données (NONE/LOWER/GREATER/LOWER_AND_GREATER/null)
    public string? MerchantComment { get; set; } // Commentaire associé à l'ordre de paiement.
    public string? Message { get; set; } // Message de l'ordre de paiement.
    public string? Description { get; set; } // 
    public string? FormAction { get; set; } // Type de comportement souhaité lors de la création de la transaction (PAYMENT/REGISTER/REGISTER_PAY/REGISTER_UPDATE/REGISTER_UPDATE_PAY/ASK_REGISTER_PAY/null)
    public string? PaymentMethodToken { get; set; } // 
    public object? Metadata { get; set; } // Valeurs personnalisées rattachées à la transaction, au format json.
    public Customer? Customer { get; set; }
    public Object? AcquirerTransientData { get; set; } // 
    public string[]? PaymentMethods { get; set; } // 
    public string? ReturnMode { get; set; } // méthode de transmission des données utilisée lors du retour vers le site marchand (NONE/GET/POST/null)
    public string? ReturnUrl { get; set; } // URL où sera redirigé par défaut l’acheteur après un appui sur le bouton Retourner à la boutique , si les URL errorUrl , refusedUrl , successUrl ou cancelUrl ne sont pas renseignées.
    public string? CancelUrl { get; set; } // URL où sera redirigé l’acheteur si celui-ci appuie sur Annuler et retourner à la boutique avant d'avoir procédé au paiement
    public string? SuccessUrl { get; set; } // URL où sera redirigé l’acheteur en cas de succès du paiement, après appui du bouton Retourner à la boutique
    public string? RefusedUrl { get; set; } // URL où sera redirigé l’acheteur en cas de refus, après appui du bouton Retourner à la boutique
    public string? ErrorUrl { get; set; } // URL où sera redirigé l’acheteur en cas d'erreur de traitement interne.
    public string? PostWalletUrl { get; set; } // URL vers laquelle sera redirigé l'acheteur lors d'un paiement via un wallet en deux étapes.
    public string? IpnTargetUrl { get; set; } // Vous pouvez surcharger l’URL de notification instantanée (également appelée IPN) dans le formulaire dans le cas où vous utilisez une seule boutique pour différents canaux de ventes, différentes typologies de paiement, différentes langues etc...
    public string? RedirectSuccessTimeout { get; set; } // délai en secondes avant redirection automatique vers le site marchand à la fin d’un paiement accepté.
    public string? RedirectErrorTimeout { get; set; } // délai en secondes avant redirection automatique vers le site marchand à la fin d’un paiement refusé.

    public string? FormToken { get; set; } // CB alias
    public string? Type { get; set; }

    public string? SubscriptionId { get; set; } // Identifiant de l'abonnement.
    public string? Rrule { get; set; } // Description de la règle de l'abonnement sous forme de rrule (RFC-5545). Il est impossible de définir des périodes d’abonnement inférieures à une journée.
    public DateTimeOffset? EffectDate { get; set; } // Date de début de l’abonnement au format ISO 8601. Il est recommandé de transmettre une valeur dans le fuseau UTC.L'heure doit être fixée à "00:00:00".
    public int? InitialAmount { get; set; } // Montant des premières échéances. Sa valeur doit être un entier positif (ex: 1234 pour 12.34 EUR).
    public int? InitialAmountNumber { get; set; } // Nombre d'échéances auxquelles appliquer le montant défini dans initalAmount.

    public string? CancellationDate { get; set; } // Date de résiliation de l'alias (Token).
    public string? PaymentMethodType { get; set; } // Type de moyen de paiement. Exemple: PAYCONIQ
    public string? Status { get; set; }
    public TokenDetails? TokenDetails { get; set; }

    public List<TransactionSystempay>? Transactions { get; set; }

    public int? ResponseCode { get; set; }
}
