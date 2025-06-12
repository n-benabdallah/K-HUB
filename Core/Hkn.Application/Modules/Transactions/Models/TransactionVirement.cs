namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionVirement : Transaction
{
    public Guid ClientRibId { get; set; }
    public DateTimeOffset? TransfertDate { get; set; }
    public DateTimeOffset? VirementDate { get; set; }
    public Guid? LotId { get; set; }
}
