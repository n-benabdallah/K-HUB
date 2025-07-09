namespace Hkn.Infrasctructure.Systempay.Models;

public class TokenDetails
{
    public string? EffectiveBrand { get; set; } // Marque de la carte.
    public string? Pan { get; set; } // Numéro de carte tronqué.
    public string? ExpiryMonth { get; set; } // Mois d’expiration sur 2 chiffres. Exemple : "09" pour septembre.
    public string? ExpiryYear { get; set; } // Année d’expiration sur 2 chiffres. Exemple : "25" pour 2025.
    public string? Country { get; set; } // Code pays de la carte.
    public string? IssuerCode { get; set; } // Code banque associé à la banque émettrice.
    public string? IssuerName { get; set; } // Nom de la banque associé à la banque émettrice.
    public string? EffectiveProductCode { get; set; } // Code produit de la carte utilisée pour le paiement.
    public string? PaymentSource { get; set; } // Origine du paiement.
    public string? Mid { get; set; } // Numéro de contrat commerçant. Si ce champ est renseigné, veillez à utiliser le bon contrat en fonction du réseau de la carte.
}
