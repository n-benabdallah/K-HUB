namespace Hkn.Infrasctructure.Systempay.Models;

public class BillingDetails
{
    public string? Title { get; set; } // Civilité de l’acheteur.
    public string? Category { get; set; } // Type de client.
    public string? FirstName { get; set; } // Prénom de l'acheteur.
    public string? LastName { get; set; } // Nom de l'acheteur.
    public string? PhoneNumber { get; set; } // Numéro de téléphone de l'acheteur.
    public string? StreetNumber { get; set; } // Numéro de rue de l'adresse de facturation.
    public string? Adress { get; set; } // Adresse de facturation.
    public string? District { get; set; } // Adresse de facturation.
    public string? ZipCode { get; set; } // Code postal de l'adresse de facturation.
    public string? City { get; set; } // Ville de facturation.
    public string? State { get; set; } // Région (état) de l'adresse de facturation. Il est recommandé mais non obligatoire de passer la valeur en ISO-3166-2.
    public string? Country { get; set; } // Ville de facturation.
    public string? Language { get; set; } // Code de la langue de l'acheteur. Permet de spécifier la langue dans laquelle sont envoyés les e-mails de confirmation de paiement.
    public string? CellPhoneNumber { get; set; } // Téléphone portable de l'acheteur.
    public string? IdentityCode { get; set; } // Identifiant national. Permet d'identifier de façon unique chaque citoyen au sein d'un pays.
    public string? IdentityType { get; set; } // Type de pièce d'identité.
    public string? LegalName { get; set; } // Raison sociale.
}
