namespace Hkn.Domain.Modules.Transactions.Entities;

public class LienSystempayTransactionEntity
{
    public required Guid ModuleId { get; set; }
    public required string SystempayId { get; set; }
    public required string LienTransaction { get; set; }
}
