namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class PrelevementPaymentInfo
{
    public string? PaymentInfoId { get; set; } // Identifiant du lot
    public required string CreditorName { get; set; } //	Nom du créancier 
    public required string CreditorAdress { get; set; } // Adresse postale du créancier 
    public required string CreditorCountry { get; set; } // Pays du créancier (FR)
    public required string CreditorIBAN { get; set; }
    public required string CreditorBIC { get; set; }
    public required string CreditorIdentifier { get; set; } // ICS
    public DateTime RequestedCollectionDate { get; set; } // Date d’exécution demandée
    public required string SequenceType { get; set; } = "RCUR"; // FRST / RCUR / OOFF / FNAL
    public List<DirectDebitTransaction> Transactions { get; set; } = new();
}
