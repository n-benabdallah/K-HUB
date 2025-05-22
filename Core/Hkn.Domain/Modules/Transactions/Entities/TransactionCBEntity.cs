namespace Hkn.Domain.Modules.Transactions.Entities;

public class TransactionCBEntity : TransactionEntity
{
    public DateTimeOffset ExpirationLienDate { get; set; }
}
