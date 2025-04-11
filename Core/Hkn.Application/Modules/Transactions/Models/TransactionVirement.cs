namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionVirement : Transaction
{
    public Guid ClientRibId { get; set; }
    public DateTimeOffset? DateTransfert { get; set; }
    public DateTimeOffset? DateVirement { get; set; }
}
