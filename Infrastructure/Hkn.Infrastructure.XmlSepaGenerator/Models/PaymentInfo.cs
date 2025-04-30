namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class PaymentInfo
{
    public string PaymentInfoId { get; set; }
    public string CreditorName { get; set; }
    public string CreditorIBAN { get; set; }
    public string CreditorIdentifier { get; set; } // ICS
    public DateTime RequestedCollectionDate { get; set; }
    public string SequenceType { get; set; } = "RCUR"; // FRST / RCUR / OOFF / FNAL
    public List<DirectDebitTransaction> Transactions { get; set; } = new();
}
