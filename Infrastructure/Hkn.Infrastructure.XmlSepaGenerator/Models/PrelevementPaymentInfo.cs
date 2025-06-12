namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class PrelevementPaymentInfo
{
    public string PaymentInfoId { get; set; } // Identifiant du lot
    public string CreditorName { get; set; } //	Nom du créancier 
    public string CreditorAdress { get; set; } // Adresse postale du créancier 
    public string CreditorCountry { get; set; } // Pays du créancier (FR)
    public string CreditorIBAN { get; set; }
    public string CreditorBIC { get; set; }
    public string CreditorIdentifier { get; set; } // ICS
    public DateTime RequestedCollectionDate { get; set; } // Date d’exécution demandée
    public string SequenceType { get; set; } = "RCUR"; // FRST / RCUR / OOFF / FNAL
    public List<DirectDebitTransaction> Transactions { get; set; } = new();
}
