namespace Hkn.Domain.Modules.Transactions.Entities;

public class TransactionPrelevementSepaEntity : TransactionEntity
{
    public Guid MandatId { get; set; }
    public DateTimeOffset? DateTransfert { get; set; }
    public DateTimeOffset? DatePrelevement { get; set; }
}
