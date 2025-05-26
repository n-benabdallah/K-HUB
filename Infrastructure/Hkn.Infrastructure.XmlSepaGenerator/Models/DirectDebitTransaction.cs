namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class DirectDebitTransaction
{
    public string EndToEndId { get; set; } // ID unique visible par créancier et débiteur
    public string MandateId { get; set; } // Référence du mandat
    public DateTime MandateSignatureDate { get; set; }// Date de signature du mandat
    public string DebtorName { get; set; }// Nom du débiteur
    public string DebtorCountry { get; set; }// Pays du débiteur
    public string DebtorAdress { get; set; }// Adresse du débiteur
    public string DebtorIban { get; set; }
    public string DebtorBic { get; set; }
    public decimal Amount { get; set; } // Montant prélevé
    public string Currency { get; set; } // Devise
    public string RemittanceInfo { get; set; } // Information de facturation (libellé visible)
}
