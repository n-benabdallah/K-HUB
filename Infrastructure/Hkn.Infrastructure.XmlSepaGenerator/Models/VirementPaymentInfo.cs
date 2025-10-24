namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class VirementPaymentInfo
{
    public required string PaymentInfoId { get; set; } // Identifiant du lot
    public required string DebtorName { get; set; } //	Nom du débiteur 
    public required string DebtorAdress { get; set; } // Adresse postale du débiteur 
    public required string DebtorCountry { get; set; } // Pays du débiteur (FR)
    public required string DebtorIBAN { get; set; }
    public required string DebtorBIC { get; set; }
    public string? CreditorIdentifier { get; set; } // ICS
    public required DateTime RequestedExecutionDate { get; set; } // Date d’exécution demandée
    public required string Currency { get; set; } = "EUR"; // Devise
    public List<CreditTransferTransaction> Transactions { get; set; } = [];
}
