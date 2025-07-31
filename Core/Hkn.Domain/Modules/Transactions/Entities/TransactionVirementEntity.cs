namespace Hkn.Domain.Modules.Transactions.Entities;

public class TransactionVirementEntity : TransactionEntity
{
    public Guid ClientRibId { get; set; }
    public DateTimeOffset? TransfertDate { get; set; }
    public DateTimeOffset? VirementDate { get; set; }
    public Guid? LotId { get; set; }

    public virtual LotVirementsEntity? Lot { get; set; }
}
