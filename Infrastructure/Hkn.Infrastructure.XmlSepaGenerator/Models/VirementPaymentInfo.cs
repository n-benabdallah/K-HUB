namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class VirementPaymentInfo
{
    public string PaymentInfoId { get; set; } // Identifiant du lot
    public string DebtorName { get; set; } //	Nom du débiteur 
    public string DebtorAdress { get; set; } // Adresse postale du débiteur 
    public string DebtorCountry { get; set; } // Pays du débiteur (FR)
    public string DebtorIBAN { get; set; }
    public string DebtorBIC { get; set; }
    public string CreditorIdentifier { get; set; } // ICS
    public DateTime RequestedExecutionDate { get; set; } // Date d’exécution demandée
    public string Currency { get; set; } = "EUR"; // Devise
    public List<CreditTransferTransaction> Transactions { get; set; } = new();
}
