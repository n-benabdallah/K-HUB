namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class CreditTransferTransaction
{
    public string EndToEndId { get; set; } // ID unique visible par créancier et débiteur
    public string CreditorName { get; set; }// Nom du créancier
    public string CreditorCountry { get; set; }// Pays du créancier
    public string CreditorAdress { get; set; }// Adresse du créancier
    public string CreditorIban { get; set; }
    public string CreditorBic { get; set; }
    public decimal Amount { get; set; } // Montant prélevé
    public string Currency { get; set; } // Devise
    public string RemittanceInfo { get; set; } // Information de facturation (libellé visible)
}
