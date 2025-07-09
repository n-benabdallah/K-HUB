namespace Hkn.Domain.Modules.Transactions.Entities;

public class LienSystempayTransactionPrelevementCBEntity
{
    public required Guid ModuleId { get; set; }
    public required string SystempayId { get; set; }
    public required string UrlTransaction { get; set; }
}
