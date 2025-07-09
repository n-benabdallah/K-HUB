namespace Hkn.Infrasctructure.Systempay.Models;

public class Token
{
    public string? CancellationDate { get; set; } // Date de résiliation de l'alias (Token).
    public string? CreationDate { get; set; } // Date et heure de création de l'alias (token).
    public string? PaymentMethodToken { get; set; } // Alias (ou token) associé à un moyen de paiement.
    public string? PaymentMethodType { get; set; } // Type de moyen de paiement. Exemple: PAYCONIQ
    public Customer? Customer { get; set; } 
    public TokenDetails? TokenDetails { get; set; }

}
