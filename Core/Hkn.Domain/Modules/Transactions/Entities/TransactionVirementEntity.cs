namespace Hkn.Domain.Modules.Transactions.Entities;

public class TransactionVirementEntity : TransactionEntity
{
    public Guid ClientRibId { get; set; }
    public DateTimeOffset? DateTransfert { get; set; }
    public DateTimeOffset? DateVirement { get; set; }
}
