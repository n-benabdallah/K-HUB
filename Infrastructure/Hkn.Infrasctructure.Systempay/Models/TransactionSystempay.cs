namespace Hkn.Infrasctructure.Systempay.Models;

public class TransactionSystempay
{
    public string? ShopId { get; set; } // Identifiant de la boutique.
    public string? Uuid { get; set; } // Référence unique de la transaction générée par la plateforme de paiement.
    public string? PaymentMethodType { get; set; } // Type de moyen de paiement. Exemple: PAYCONIQ
    public string? PaymentMethodToken { get; set; } // Alias (ou token) associé à un moyen de paiement.
    public string? DetailedStatus { get; set; } // Le paramètre detailedStatus donne des informations détaillées sur le statut du paiement. Chacun des statuts est propre au moyen de paiement utilisé. 
    public string? Status { get; set; } // Statut simplifié de la transaction. Il est commun à tous les modes de paiement. Il vous permet d'implementer un code générique compatible avec tous les moyens de paiements.
    public string? Amount { get; set; } // Montant du paiement dans sa plus petite unité monétaire (le centime pour l'euro).
    public string? Currency { get; set; } // Devise du paiement. Code alphabétique en majuscule selon la norme ISO 4217 alpha-3.
    public string? CreationDate { get; set; } // Date et heure d'enregistrement de la transaction.
    public string? ErrorCode { get; set; } // Code d'erreur.
    public string? ErrorMessage { get; set; } // Message d'erreur.
    public string? DetailedErrorCode { get; set; } // Code d'erreur détaillé retourné par l'acquéreur, sans filtre ni modification.
    public string? DetailedErrorMessage { get; set; } // Message d'erreur détaillé retourné par l'application de paiement sans filtre.
    public string? EffectiveStrongAuthentication { get; set; } // Indique si le porteur s'est authentifié avec succès durant le paiement.
    public string? Metadata { get; set; } // Valeurs personnalisées rattachées à la transaction, au format JSON.
}
