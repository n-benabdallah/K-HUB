namespace Hkn.Infrasctructure.Systempay.Models;

public class Subscription
{
    //public string? SubscriptionId { get; set; } // Identifiant de l'abonnement.
    //public string? ShopId { get; set; } // Identifiant de la boutique.

    // Paramètres principaux
    public int? Amount { get; set; } // Montant du paiement dans sa plus petite unité monétaire
    public string? Currency { get; set; } // Devise du paiement
    public string? EffectDate { get; set; } // Date de début de l’abonnement au format ISO 8601. Il est recommandé de transmettre une valeur dans le fuseau UTC.L'heure doit être fixée à "00:00:00".
    //public DateTimeOffset? CancelDate { get; set; } // Date de résiliation de l'abonnement.
    public string? PaymentMethodToken { get; set; } // Alias (ou token) associé à un moyen de paiement.
    public string? Rrule { get; set; } // Description de la règle de l'abonnement sous forme de rrule (RFC-5545). Il est impossible de définir des périodes d’abonnement inférieures à une journée.
    public string? OrderId { get; set; } // Référence de la commande définie par le marchand.

    // options générales
    public string? Comment { get; set; } // Commentaire libre.
    public string? Description { get; set; } // Description associée à l'abonnement.
    public int? InitialAmount { get; set; } // Montant des premières échéances. Sa valeur doit être un entier positif (ex: 1234 pour 12.34 EUR).
    public int? InitialAmountNumber { get; set; } // Nombre d'échéances auxquelles appliquer le montant défini dans initalAmount.
    public object? Metadata { get; set; } // Valeurs personnalisées rattachées à la transaction, au format json.

    //public int? PastPaymentsNumber { get; set; } // Nombre de versements échus.
    //public int? TotalPaymentsNumber { get; set; } // Nombre total de paiements.
}
