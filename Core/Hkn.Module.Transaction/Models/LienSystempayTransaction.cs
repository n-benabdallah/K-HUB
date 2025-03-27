namespace Hkn.Module.Transactions.Models;

public class LienSystempayTransaction
{
    public required Guid ModuleId { get; set; }
    public required string SystempayId { get; set; }
    public required string UrlTransaction { get; set; }
}
