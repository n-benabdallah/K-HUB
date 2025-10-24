namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class CreditTransferTransaction
{
    public required string EndToEndId { get; set; } // ID unique visible par créancier et débiteur
    public required string CreditorName { get; set; }// Nom du créancier
    public required string CreditorCountry { get; set; }// Pays du créancier
    public required string CreditorAdress { get; set; }// Adresse du créancier
    public required string CreditorIban { get; set; }
    public required string CreditorBic { get; set; }
    public required decimal Amount { get; set; } // Montant prélevé
    public required string Currency { get; set; } // Devise
    public required string RemittanceInfo { get; set; } // Information de facturation (libellé visible)
}
