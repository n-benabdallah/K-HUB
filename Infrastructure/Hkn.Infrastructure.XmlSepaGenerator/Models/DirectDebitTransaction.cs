namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class DirectDebitTransaction
{
    public required string EndToEndId { get; set; } // ID unique visible par créancier et débiteur
    public required string MandateId { get; set; } // Référence du mandat
    public required DateTime MandateSignatureDate { get; set; }// Date de signature du mandat
    public required string DebtorName { get; set; }// Nom du débiteur
    public required string DebtorCountry { get; set; }// Pays du débiteur
    public required string DebtorAdress { get; set; }// Adresse du débiteur
    public required string DebtorIban { get; set; }
    public required string DebtorBic { get; set; }
    public required decimal Amount { get; set; } // Montant prélevé
    public required string Currency { get; set; } // Devise
    public required string RemittanceInfo { get; set; } // Information de facturation (libellé visible)
}
