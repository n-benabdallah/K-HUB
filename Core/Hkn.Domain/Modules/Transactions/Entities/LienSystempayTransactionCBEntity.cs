namespace Hkn.Domain.Modules.Transactions.Entities;

public class LienSystempayTransactionCBEntity
{
    public required Guid ModuleId { get; set; }
    public required string SystempayId { get; set; }
    public required string UrlTransaction { get; set; }
}
