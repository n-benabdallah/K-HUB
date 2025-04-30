namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class DirectDebitTransaction
{
    public string EndToEndId { get; set; }
    public string MandateId { get; set; }
    public DateTime MandateSignatureDate { get; set; }
    public string DebtorName { get; set; }
    public string DebtorIban { get; set; }
    public decimal Amount { get; set; }
    public string RemittanceInfo { get; set; }
}
