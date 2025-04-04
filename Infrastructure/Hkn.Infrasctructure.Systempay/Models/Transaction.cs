namespace Hkn.Infrasctructure.Systempay.Models;

public class Transaction
{
    public string? Uuid { get; set; }
    public int? Amount { get; set; }
    public string? Currency { get; set; }
    public DateTime? CreationDate { get; set; }
    public string? Status { get; set; }
    public string? DetailedStatus { get; set; }
    public string? PaymentMethodToken { get; set; }
    public string? PaymentMethodType { get; set; }
}
