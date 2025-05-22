namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionPrelevementSepa : Transaction
{
    public Guid MandatId { get; set; }
    public DateTimeOffset? TransfertDate { get; set; }
    public DateTimeOffset? PrelevementDate { get; set; }
    public Guid? LotId { get; set; }
}
