namespace Hkn.Domain.Modules.Transactions.Entities;

public class TransactionPrelevementSepaEntity : TransactionEntity
{
    public Guid MandatId { get; set; }
    public DateTimeOffset? TransfertDate { get; set; }
    public DateTimeOffset? PrelevementDate { get; set; }
    public Guid? LotId { get; set; }

    public virtual LotPrelevementsEntity? Lot { get; set; }
}
