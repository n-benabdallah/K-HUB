namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionPrelevementCB : Transaction
{
    public DateTimeOffset? PrelevementDate { get; set; }
    public Guid? AbonnementId { get; set; }
}
